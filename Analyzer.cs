namespace Cortex_MVP;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;

public class SolutionAnalyzer
{
    // Namespaces whose types we tag as System and still map (calls, deps)
    // but do not treat as first-class project classes.
    private static readonly string[] SystemPrefixes =
    [
        "System", "Microsoft", "Newtonsoft", "AutoMapper",
        "FluentValidation", "MediatR", "Serilog", "NLog",
        "Moq", "xUnit", "NUnit", "Autofac", "Castle",
        "StackExchange", "Dapper",
    ];

    public async Task<GraphModel> AnalyzeAsync(string solutionPath)
    {
        var solutionRoot = Path.GetDirectoryName(Path.GetFullPath(solutionPath)) ?? "";

        var model = new GraphModel
        {
            SolutionName = Path.GetFileNameWithoutExtension(solutionPath),
            SolutionPath  = solutionPath,
            AnalyzedAt    = DateTime.UtcNow,
        };

        Microsoft.Build.Locator.MSBuildLocator.RegisterDefaults();

        Console.WriteLine("Opening solution...");
        using var workspace = MSBuildWorkspace.Create();
        workspace.WorkspaceFailed += (_, e) =>
            Console.Error.WriteLine($"  [warn] {e.Diagnostic.Message}");

        var solution = await workspace.OpenSolutionAsync(solutionPath);

        var allDocs = solution.Projects.SelectMany(p => p.Documents).ToList();
        Console.WriteLine($"  {solution.Projects.Count()} project(s), {allDocs.Count} file(s)\n");

        int done = 0;
        foreach (var project in solution.Projects)
        {
            foreach (var document in project.Documents)
            {
                done++;
                PrintProgress(done, allDocs.Count, document.Name);

                var root  = await document.GetSyntaxRootAsync();
                var sem   = await document.GetSemanticModelAsync();
                if (root == null || sem == null) continue;

                var filePath = document.FilePath ?? "";
                var isExternal = LayerResolver.IsExternalPath(filePath, solutionRoot);

                foreach (var typeDecl in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    if (sem.GetDeclaredSymbol(typeDecl) is not INamedTypeSymbol sym) continue;
                    ProcessType(sym, typeDecl, sem, filePath, solutionRoot, isExternal, model);
                }
            }
        }

        Console.WriteLine("\n\nDetecting patterns...");
        model.Patterns.AddRange(PatternDetector.Detect(model));

        return model;
    }

    // -----------------------------------------------------------------------

    private static void ProcessType(
        INamedTypeSymbol sym,
        TypeDeclarationSyntax typeDecl,
        SemanticModel sem,
        string filePath,
        string solutionRoot,
        bool isExternal,
        GraphModel model)
    {
        var ns        = sym.ContainingNamespace.ToDisplayString();
        var isSystem  = IsSystem(ns);
        var layer     = isSystem ? "System" : isExternal ? "External" : LayerResolver.FromNamespace(ns);

        var attrs = typeDecl.AttributeLists
            .SelectMany(al => al.Attributes)
            .Select(a => a.Name.ToString())
            .ToList();

        var role = ClassRoleResolver.Resolve(
            sym.Name, ns, attrs, sym.TypeKind == TypeKind.Interface);

        var relativePath = (!isExternal && !string.IsNullOrEmpty(filePath))
            ? filePath[solutionRoot.Length..].TrimStart(Path.DirectorySeparatorChar)
            : "";

        var classNode = new ClassNode(
            Name:        sym.Name,
            FullName:    sym.ToDisplayString(),
            Namespace:   ns,
            FilePath:    relativePath,
            Layer:       layer,
            IsInterface: sym.TypeKind == TypeKind.Interface,
            IsAbstract:  sym.IsAbstract,
            IsSystem:    isSystem || isExternal,
            Attributes:  attrs,
            Role:        role);

        model.AddClass(classNode);

        // Inheritance
        if (sym.BaseType is { SpecialType: not SpecialType.System_Object } baseType)
        {
            EnsureClass(baseType, model);
            model.AddRelationship(classNode.FullName, baseType.ToDisplayString(), RelationshipType.Extends);
        }

        // Interfaces
        foreach (var iface in sym.Interfaces)
        {
            EnsureClass(iface, model);
            model.AddRelationship(classNode.FullName, iface.ToDisplayString(), RelationshipType.Implements);
        }

        // Folder link
        if (!string.IsNullOrEmpty(relativePath))
        {
            var folderPath = Path.GetDirectoryName(relativePath) ?? "";
            if (!string.IsNullOrEmpty(folderPath))
            {
                var folderName = Path.GetFileName(folderPath);
                model.Folders.Add(new FolderNode(folderName, folderPath));
                model.AddRelationship(classNode.FullName, folderPath, RelationshipType.InFolder);
            }
        }

        // Constructor injections
        foreach (var ctor in typeDecl.Members.OfType<ConstructorDeclarationSyntax>())
        {
            foreach (var param in ctor.ParameterList.Parameters)
            {
                if (param.Type is null) continue;
                var depSym = sem.GetTypeInfo(param.Type).Type as INamedTypeSymbol;
                if (depSym == null) continue;

                EnsureClass(depSym, model);
                model.AddRelationship(classNode.FullName, depSym.ToDisplayString(), RelationshipType.Injects);
            }
        }

        // Methods + call graph
        foreach (var method in typeDecl.Members.OfType<MethodDeclarationSyntax>())
        {
            var methodName     = method.Identifier.Text;
            var methodFullName = $"{sym.ToDisplayString()}.{methodName}";

            var methodAttrs = method.AttributeLists
                .SelectMany(al => al.Attributes)
                .Select(a => a.Name.ToString())
                .ToList();

            var httpMethod = ResolveHttpMethod(methodAttrs);
            var returnType = method.ReturnType.ToString();
            var isAsync    = returnType.Contains("Task") ||
                             method.Modifiers.Any(m => m.Text == "async");

            model.AddMethod(new MethodNode(
                FullName:     methodFullName,
                Name:         methodName,
                ClassFullName: classNode.FullName,
                ReturnType:   returnType,
                IsAsync:      isAsync,
                IsEndpoint:   httpMethod != null,
                HttpMethod:   httpMethod,
                Route:        ExtractRoute(method, methodAttrs)));

            model.AddRelationship(classNode.FullName, methodFullName, RelationshipType.Declares);

            // Invocations
            foreach (var inv in method.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (sem.GetSymbolInfo(inv).Symbol is not IMethodSymbol called) continue;
                var calledType = called.ContainingType;
                if (calledType == null || calledType.Name == sym.Name) continue;

                var calledFullName = $"{calledType.ToDisplayString()}.{called.Name}";

                EnsureClass(calledType, model);
                model.AddMethod(new MethodNode(
                    FullName:     calledFullName,
                    Name:         called.Name,
                    ClassFullName: calledType.ToDisplayString(),
                    ReturnType:   called.ReturnType.ToDisplayString(),
                    IsAsync:      called.IsAsync,
                    IsEndpoint:   false,
                    HttpMethod:   null,
                    Route:        null));

                model.AddRelationship(methodFullName, calledFullName, RelationshipType.Calls);
            }
        }
    }

    private static void EnsureClass(INamedTypeSymbol sym, GraphModel model)
    {
        var ns       = sym.ContainingNamespace?.ToDisplayString() ?? "";
        var fullName = sym.ToDisplayString();
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(sym.Name)) return;

        model.AddClass(new ClassNode(
            Name:        sym.Name,
            FullName:    fullName,
            Namespace:   ns,
            FilePath:    "",
            Layer:       IsSystem(ns) ? "System" : "External",
            IsInterface: sym.TypeKind == TypeKind.Interface,
            IsAbstract:  sym.IsAbstract,
            IsSystem:    true,
            Attributes:  [],
            Role:        ClassRole.System));
    }

    private static bool IsSystem(string ns) =>
        SystemPrefixes.Any(p => ns.StartsWith(p, StringComparison.OrdinalIgnoreCase));

    private static string? ResolveHttpMethod(List<string> attrs)
    {
        if (attrs.Any(a => a.Contains("HttpGet")))    return "GET";
        if (attrs.Any(a => a.Contains("HttpPost")))   return "POST";
        if (attrs.Any(a => a.Contains("HttpPut")))    return "PUT";
        if (attrs.Any(a => a.Contains("HttpDelete"))) return "DELETE";
        if (attrs.Any(a => a.Contains("HttpPatch")))  return "PATCH";
        return null;
    }

    private static string? ExtractRoute(MethodDeclarationSyntax method, List<string> attrs)
    {
        // Pull literal string from [HttpGet("route")] / [Route("route")]
        foreach (var attrList in method.AttributeLists)
        {
            foreach (var attr in attrList.Attributes)
            {
                var attrName = attr.Name.ToString();
                if (!attrName.StartsWith("Http") && !attrName.StartsWith("Route")) continue;

                var lit = attr.ArgumentList?.Arguments
                    .Select(a => a.Expression)
                    .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.LiteralExpressionSyntax>()
                    .FirstOrDefault();

                if (lit != null) return lit.Token.ValueText;
            }
        }
        return null;
    }

    private static void PrintProgress(int done, int total, string fileName)
    {
        var pct  = (int)((double)done / total * 100);
        var bar  = new string('█', pct / 5).PadRight(20);
        var name = fileName.Length > 30 ? "..." + fileName[^27..] : fileName.PadRight(30);
        Console.Write($"\r  [{bar}] {pct,3}%  {name}");
    }
}

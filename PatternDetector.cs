namespace Cortex_MVP;

public static class PatternDetector
{
    public static List<DetectedPattern> Detect(GraphModel model)
    {
        var patterns = new List<DetectedPattern>();

        DetectCleanArchitecture(model, patterns);
        DetectCqrs(model, patterns);
        DetectFluentValidation(model, patterns);
        DetectRepositoryPattern(model, patterns);
        DetectModularDi(model, patterns);
        DetectGodClasses(model, patterns);

        return patterns;
    }

    private static void DetectCleanArchitecture(GraphModel model, List<DetectedPattern> out_)
    {
        var layers = model.Classes
            .Where(c => !c.IsSystem)
            .Select(c => c.Layer)
            .ToHashSet();

        var present = new List<string>();
        if (layers.Contains("API")) present.Add("API");
        if (layers.Contains("Application")) present.Add("Application");
        if (layers.Contains("Domain")) present.Add("Domain");
        if (layers.Contains("Infrastructure")) present.Add("Infrastructure");

        if (present.Count >= 3)
            out_.Add(new DetectedPattern(
                "Clean Architecture",
                "Layered separation of concerns — each layer depends only inward.",
                present.Select(l => $"{l} layer present").ToList()));
    }

    private static void DetectCqrs(GraphModel model, List<DetectedPattern> out_)
    {
        var handlers  = model.Classes.Where(c => c.Role == ClassRole.Handler).ToList();
        var commands  = model.Classes.Where(c => !c.IsSystem && c.Name.EndsWith("Command")).ToList();
        var queries   = model.Classes.Where(c => !c.IsSystem && c.Name.EndsWith("Query")).ToList();

        if (handlers.Count + commands.Count + queries.Count > 0)
            out_.Add(new DetectedPattern(
                "CQRS / MediatR",
                "Commands and queries are handled by dedicated handler classes.",
                [
                    $"{handlers.Count} handler(s)",
                    $"{commands.Count} command(s)",
                    $"{queries.Count} quer(ies)",
                ]));
    }

    private static void DetectFluentValidation(GraphModel model, List<DetectedPattern> out_)
    {
        var validators = model.Classes.Where(c => c.Role == ClassRole.Validator).ToList();
        if (validators.Count == 0) return;

        out_.Add(new DetectedPattern(
            "FluentValidation",
            "Input validation via AbstractValidator<T> subclasses.",
            [$"{validators.Count} validator(s): {string.Join(", ", validators.Take(4).Select(v => v.Name))}"]));
    }

    private static void DetectRepositoryPattern(GraphModel model, List<DetectedPattern> out_)
    {
        var repos = model.Classes.Where(c => c.Role == ClassRole.Repository).ToList();
        if (repos.Count == 0) return;

        var dbContexts = model.Classes
            .Where(c => c.Name.EndsWith("DbContext") || c.Name.EndsWith("Context"))
            .ToList();

        out_.Add(new DetectedPattern(
            dbContexts.Count > 0 ? "Repository Pattern + Entity Framework" : "Repository Pattern",
            "Data access is abstracted behind repository interfaces.",
            [
                $"{repos.Count} repositor(ies)",
                .. dbContexts.Select(d => $"DbContext: {d.Name}"),
            ]));
    }

    private static void DetectModularDi(GraphModel model, List<DetectedPattern> out_)
    {
        var modules = model.Classes.Where(c => c.Role == ClassRole.Module).ToList();
        if (modules.Count == 0) return;

        out_.Add(new DetectedPattern(
            "Modular DI",
            "Dependency injection is organised into self-contained modules.",
            [$"{modules.Count} module(s): {string.Join(", ", modules.Select(m => m.Name))}"]));
    }

    private static void DetectGodClasses(GraphModel model, List<DetectedPattern> out_)
    {
        var depCounts = model.Relationships
            .Where(r => r.Type == RelationshipType.Injects)
            .GroupBy(r => r.FromId)
            .Select(g => (FullName: g.Key, Count: g.Count()))
            .Where(x => x.Count >= 5)
            .OrderByDescending(x => x.Count)
            .ToList();

        if (depCounts.Count == 0) return;

        out_.Add(new DetectedPattern(
            "God Class Warning",
            "Classes with 5+ injected dependencies are harder to test and maintain.",
            depCounts.Take(5)
                .Select(x => $"{x.FullName.Split('.').Last()} ({x.Count} deps)")
                .ToList()));
    }
}

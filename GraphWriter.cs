namespace Cortex_MVP;

using Neo4j.Driver;

public class GraphWriter(string uri, string user, string password) : IAsyncDisposable
{
    private readonly IDriver _driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
    private const int BatchSize = 500;

    public async Task ClearAsync()
    {
        await using var s = _driver.AsyncSession();
        await s.RunAsync("MATCH (n) DETACH DELETE n");
    }

    public async Task WriteModelAsync(GraphModel model)
    {
        await EnsureIndexesAsync();

        Console.Write("  Writing classes     ...");
        await BatchAsync(model.Classes, WriteClassBatchAsync);
        Console.WriteLine($" {model.Classes.Count}");

        Console.Write("  Writing methods     ...");
        await BatchAsync(model.Methods, WriteMethodBatchAsync);
        Console.WriteLine($" {model.Methods.Count}");

        Console.Write("  Writing folders     ...");
        var folders = model.Folders.DistinctBy(f => f.FullPath).ToList();
        await BatchAsync(folders, WriteFolderBatchAsync);
        Console.WriteLine($" {folders.Count}");

        Console.Write("  Writing relationships...");
        await WriteRelationshipsAsync(model.Relationships);
        Console.WriteLine($" {model.Relationships.Count}");

        if (model.Patterns.Any())
        {
            Console.Write("  Writing patterns    ...");
            await WritePatternsAsync(model);
            Console.WriteLine($" {model.Patterns.Count}");
        }
    }

    // -----------------------------------------------------------------------

    private async Task EnsureIndexesAsync()
    {
        await using var s = _driver.AsyncSession();
        await s.RunAsync("CREATE INDEX class_fn   IF NOT EXISTS FOR (c:Class)  ON (c.fullName)");
        await s.RunAsync("CREATE INDEX method_fn  IF NOT EXISTS FOR (m:Method) ON (m.fullName)");
        await s.RunAsync("CREATE INDEX folder_fp  IF NOT EXISTS FOR (f:Folder) ON (f.fullPath)");
    }

    private async Task BatchAsync<T>(List<T> items, Func<List<T>, IAsyncSession, Task> fn)
    {
        if (items.Count == 0) return;
        await using var s = _driver.AsyncSession();
        for (int i = 0; i < items.Count; i += BatchSize)
            await fn(items.Skip(i).Take(BatchSize).ToList(), s);
    }

    private static Task WriteClassBatchAsync(List<ClassNode> batch, IAsyncSession s) =>
        s.RunAsync(@"
            UNWIND $nodes AS n
            MERGE (c:Class {fullName: n.fullName})
            SET c.name        = n.name,
                c.namespace   = n.ns,
                c.filePath    = n.filePath,
                c.layer       = n.layer,
                c.isInterface = n.isInterface,
                c.isAbstract  = n.isAbstract,
                c.isSystem    = n.isSystem,
                c.role        = n.role,
                c.attributes  = n.attrs",
            new
            {
                nodes = batch.Select(n => new
                {
                    fullName    = n.FullName,
                    name        = n.Name,
                    ns          = n.Namespace,
                    filePath    = n.FilePath,
                    layer       = n.Layer,
                    isInterface = n.IsInterface,
                    isAbstract  = n.IsAbstract,
                    isSystem    = n.IsSystem,
                    role        = n.Role.ToString(),
                    attrs       = n.Attributes,
                }).ToList()
            });

    private static Task WriteMethodBatchAsync(List<MethodNode> batch, IAsyncSession s) =>
        s.RunAsync(@"
            UNWIND $nodes AS n
            MERGE (m:Method {fullName: n.fullName})
            SET m.name          = n.name,
                m.classFullName = n.classFullName,
                m.returnType    = n.returnType,
                m.isAsync       = n.isAsync,
                m.isEndpoint    = n.isEndpoint,
                m.httpMethod    = n.httpMethod,
                m.route         = n.route",
            new
            {
                nodes = batch.Select(n => new
                {
                    fullName      = n.FullName,
                    name          = n.Name,
                    classFullName = n.ClassFullName,
                    returnType    = n.ReturnType,
                    isAsync       = n.IsAsync,
                    isEndpoint    = n.IsEndpoint,
                    httpMethod    = n.HttpMethod,
                    route         = n.Route,
                }).ToList()
            });

    private static Task WriteFolderBatchAsync(List<FolderNode> batch, IAsyncSession s) =>
        s.RunAsync(@"
            UNWIND $nodes AS n
            MERGE (f:Folder {fullPath: n.fullPath})
            SET f.name = n.name",
            new { nodes = batch.Select(n => new { fullPath = n.FullPath, name = n.Name }).ToList() });

    private async Task WriteRelationshipsAsync(List<Relationship> rels)
    {
        await using var s = _driver.AsyncSession();

        foreach (var group in rels.GroupBy(r => r.Type))
        {
            var cypher = group.Key switch
            {
                RelationshipType.Extends    => ClassToClass("EXTENDS"),
                RelationshipType.Implements => ClassToClass("IMPLEMENTS"),
                RelationshipType.Injects    => ClassToClass("INJECTS"),
                RelationshipType.Declares   => @"
                    UNWIND $rels AS r
                    MATCH (c:Class  {fullName: r.from})
                    MATCH (m:Method {fullName: r.to})
                    MERGE (c)-[:DECLARES]->(m)",
                RelationshipType.Calls      => @"
                    UNWIND $rels AS r
                    MATCH (m1:Method {fullName: r.from})
                    MATCH (m2:Method {fullName: r.to})
                    MERGE (m1)-[:CALLS]->(m2)",
                RelationshipType.InFolder   => @"
                    UNWIND $rels AS r
                    MATCH (c:Class  {fullName: r.from})
                    MATCH (f:Folder {fullPath: r.to})
                    MERGE (c)-[:IN_FOLDER]->(f)",
                _ => ClassToClass(group.Key.ToString().ToUpperInvariant()),
            };

            var items = group.ToList();
            for (int i = 0; i < items.Count; i += BatchSize)
            {
                var batch = items.Skip(i).Take(BatchSize)
                    .Select(r => new { from = r.FromId, to = r.ToId })
                    .ToList();
                await s.RunAsync(cypher, new { rels = batch });
            }
        }
    }

    private static string ClassToClass(string rel) => $@"
        UNWIND $rels AS r
        MATCH (a:Class {{fullName: r.from}})
        MATCH (b:Class {{fullName: r.to}})
        MERGE (a)-[:{rel}]->(b)";

    private async Task WritePatternsAsync(GraphModel model)
    {
        await using var s = _driver.AsyncSession();
        await s.RunAsync(@"
            MERGE (sol:Solution {name: $name})
            WITH sol
            UNWIND $patterns AS p
            MERGE (pat:Pattern {name: p.name})
            SET pat.description = p.description,
                pat.evidence    = p.evidence
            MERGE (sol)-[:USES]->(pat)",
            new
            {
                name = model.SolutionName,
                patterns = model.Patterns.Select(p => new
                {
                    name        = p.Name,
                    description = p.Description,
                    evidence    = p.Evidence,
                }).ToList()
            });
    }

    public async ValueTask DisposeAsync() => await _driver.DisposeAsync();
}

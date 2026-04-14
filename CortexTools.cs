namespace Cortex_MVP;

using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;
using Neo4j.Driver;

[McpServerToolType]
public sealed class CortexTools(IDriver driver)
{
    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("Get an architecture overview of the analysed codebase: layers, roles, class counts, and detected patterns.")]
    public async Task<string> GetArchitectureOverview()
    {
        await using var s = driver.AsyncSession();

        var layerResult = await (await s.RunAsync(@"
            MATCH (c:Class) WHERE c.isSystem = false
            RETURN c.layer AS layer, c.role AS role, count(c) AS count
            ORDER BY layer, role")).ToListAsync();

        var patternResult = await (await s.RunAsync(@"
            MATCH (sol:Solution)-[:USES]->(p:Pattern)
            RETURN sol.name AS solution, p.name AS pattern, p.description AS desc, p.evidence AS evidence")).ToListAsync();

        var sb = new StringBuilder();

        sb.AppendLine("## Architecture Overview\n");
        sb.AppendLine("| Layer | Role | Count |");
        sb.AppendLine("|---|---|---|");
        foreach (var r in layerResult)
            sb.AppendLine($"| {r["layer"]} | {r["role"]} | {r["count"]} |");

        if (patternResult.Count > 0)
        {
            sb.AppendLine("\n## Detected Patterns\n");
            foreach (var r in patternResult)
            {
                sb.AppendLine($"**{r["pattern"]}** — {r["desc"]}");
                var evidence = r["evidence"] as List<object> ?? [];
                foreach (var e in evidence) sb.AppendLine($"  - {e}");
            }
        }

        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("Find classes by name (partial match). Returns details, layer, role, dependencies, and callers.")]
    public async Task<string> FindClass(
        [Description("Class name or partial name to search for")] string name)
    {
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync(@"
            MATCH (c:Class)
            WHERE toLower(c.name) CONTAINS toLower($name) AND c.isSystem = false
            OPTIONAL MATCH (c)-[:INJECTS]->(dep:Class)
            OPTIONAL MATCH (caller:Class)-[:INJECTS]->(c)
            RETURN c.name AS name, c.fullName AS fullName, c.layer AS layer,
                   c.role AS role, c.namespace AS ns, c.filePath AS file,
                   collect(DISTINCT dep.name)    AS dependsOn,
                   collect(DISTINCT caller.name) AS usedBy
            LIMIT 5", new { name })).ToListAsync();

        if (result.Count == 0) return $"No project class found matching '{name}'.";

        var sb = new StringBuilder();
        foreach (var r in result)
        {
            sb.AppendLine($"## {r["name"]} ({r["role"]})");
            sb.AppendLine($"- **Layer:** {r["layer"]}");
            sb.AppendLine($"- **Namespace:** {r["ns"]}");
            if (!string.IsNullOrEmpty(r["file"]?.ToString()))
                sb.AppendLine($"- **File:** `{r["file"]}`");
            sb.AppendLine($"- **Depends on:** {Join(r["dependsOn"])}");
            sb.AppendLine($"- **Used by:** {Join(r["usedBy"])}");
            sb.AppendLine();
        }
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("List what a class depends on (constructor-injected dependencies).")]
    public async Task<string> GetDependencies(
        [Description("Exact or partial class name")] string className)
    {
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync(@"
            MATCH (c:Class)-[:INJECTS]->(dep:Class)
            WHERE toLower(c.name) CONTAINS toLower($name)
            RETURN c.name AS source, dep.name AS dep, dep.layer AS layer,
                   dep.role AS role, dep.isSystem AS sys
            ORDER BY dep.isSystem, dep.layer",
            new { name = className })).ToListAsync();

        if (result.Count == 0) return $"No dependencies found for '{className}'.";

        var sb = new StringBuilder();
        sb.AppendLine($"## {result[0]["source"]} — Dependencies\n");
        foreach (var r in result)
            sb.AppendLine($"- **{r["dep"]}** `{r["role"]}` [{r["layer"]}]{(r["sys"] is true ? " _(external)_" : "")}");
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("Find what depends on a class — the blast radius of changing it.")]
    public async Task<string> GetDependents(
        [Description("Exact or partial class name")] string className)
    {
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync(@"
            MATCH (dependent:Class)-[:INJECTS]->(c:Class)
            WHERE toLower(c.name) CONTAINS toLower($name) AND c.isSystem = false
            RETURN c.name AS target, dependent.name AS dep,
                   dependent.layer AS layer, dependent.role AS role
            ORDER BY dependent.layer",
            new { name = className })).ToListAsync();

        if (result.Count == 0) return $"Nothing directly depends on '{className}'.";

        var sb = new StringBuilder();
        sb.AppendLine($"## {result[0]["target"]} — Blast Radius ({result.Count} dependent(s))\n");
        foreach (var r in result)
            sb.AppendLine($"- **{r["dep"]}** `{r["role"]}` [{r["layer"]}]");
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("List all HTTP API endpoints discovered in the codebase.")]
    public async Task<string> ListEndpoints()
    {
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync(@"
            MATCH (m:Method) WHERE m.isEndpoint = true
            RETURN m.httpMethod AS method, m.name AS action,
                   m.classFullName AS cls, m.route AS route
            ORDER BY m.httpMethod, m.name")).ToListAsync();

        if (result.Count == 0) return "No HTTP endpoints detected.";

        var sb = new StringBuilder();
        sb.AppendLine("## API Endpoints\n");
        sb.AppendLine("| Method | Action | Controller | Route |");
        sb.AppendLine("|---|---|---|---|");
        foreach (var r in result)
        {
            var ctrl  = r["cls"]?.ToString()?.Split('.').Last() ?? "?";
            var route = r["route"]?.ToString() ?? "—";
            sb.AppendLine($"| `{r["method"]}` | {r["action"]} | {ctrl} | {route} |");
        }
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("Trace the method call chain starting from a method name.")]
    public async Task<string> TraceCallChain(
        [Description("Method name to start tracing from (partial match)")] string methodName,
        [Description("Max depth (default 5, max 8)")] int depth = 5)
    {
        depth = Math.Clamp(depth, 1, 8);
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync($@"
            MATCH path = (m:Method)-[:CALLS*1..{depth}]->(called:Method)
            WHERE toLower(m.name) CONTAINS toLower($name)
              AND NOT m.classFullName STARTS WITH 'System'
            RETURN [n IN nodes(path) | n.fullName] AS chain
            LIMIT 10",
            new { name = methodName })).ToListAsync();

        if (result.Count == 0) return $"No call chain found starting from '{methodName}'.";

        var sb = new StringBuilder();
        sb.AppendLine($"## Call Chains from '{methodName}'\n");
        foreach (var r in result)
        {
            var chain = (r["chain"] as List<object> ?? [])
                .Select(n => n?.ToString()?.Split('.').Last() ?? "?");
            sb.AppendLine(string.Join(" → ", chain));
        }
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("List classes with the most dependencies (god class candidates) or the most callers (hotspots).")]
    public async Task<string> GetHotspots(
        [Description("'god' for classes with most deps, 'popular' for most injected (default: popular)")] string mode = "popular")
    {
        await using var s = driver.AsyncSession();
        string cypher = mode == "god"
            ? @"MATCH (c:Class)-[:INJECTS]->(dep) WHERE c.isSystem = false
                WITH c, count(dep) AS deps ORDER BY deps DESC LIMIT 15
                RETURN c.name AS Class, c.layer AS Layer, deps AS Count, 'outgoing deps' AS Type"
            : @"MATCH (dep:Class)<-[:INJECTS]-(c:Class) WHERE dep.isSystem = false
                WITH dep, count(c) AS callers ORDER BY callers DESC LIMIT 15
                RETURN dep.name AS Class, dep.layer AS Layer, callers AS Count, 'injected by' AS Type";

        var result = await (await s.RunAsync(cypher)).ToListAsync();
        if (result.Count == 0) return "No data found.";

        var sb = new StringBuilder();
        sb.AppendLine(mode == "god" ? "## God Class Candidates\n" : "## Dependency Hotspots\n");
        sb.AppendLine("| Class | Layer | Count | Type |");
        sb.AppendLine("|---|---|---|---|");
        foreach (var r in result)
            sb.AppendLine($"| {r["Class"]} | {r["Layer"]} | {r["Count"]} | {r["Type"]} |");
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    [McpServerTool]
    [Description("Run a raw Cypher query against the codebase graph. Use for advanced questions not covered by other tools.")]
    public async Task<string> RunQuery(
        [Description("A valid Cypher query")] string cypher)
    {
        await using var s = driver.AsyncSession();
        var result = await (await s.RunAsync(cypher)).ToListAsync();
        if (result.Count == 0) return "Query returned no results.";

        var keys = result[0].Keys.ToList();
        var sb   = new StringBuilder();
        sb.AppendLine($"| {string.Join(" | ", keys)} |");
        sb.AppendLine($"| {string.Join(" | ", keys.Select(_ => "---"))} |");
        foreach (var r in result.Take(50))
            sb.AppendLine($"| {string.Join(" | ", keys.Select(k => r[k]?.ToString() ?? "null"))} |");
        if (result.Count > 50) sb.AppendLine($"_...and {result.Count - 50} more rows_");
        return sb.ToString();
    }

    // -----------------------------------------------------------------------
    private static string Join(object? val) =>
        val is List<object> list && list.Count > 0
            ? string.Join(", ", list)
            : "none";
}

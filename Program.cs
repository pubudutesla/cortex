using Cortex_MVP;

// ── Entry point ─────────────────────────────────────────────────────────────

var command = args.Length > 0 ? args[0].ToLower() : "help";

switch (command)
{
    case "analyze": await RunAnalyzeAsync(args[1..]); break;
    case "serve":   await RunServeAsync(args[1..]);   break;
    default:        PrintHelp();                       break;
}

// ── Commands ─────────────────────────────────────────────────────────────────

static async Task RunAnalyzeAsync(string[] args)
{
    var solution  = Arg(args, "--solution", "-s")  ?? Abort("--solution / -s is required");
    var neo4jUri  = Arg(args, "--neo4j",   "-n")  ?? "bolt://localhost:7687";
    var neo4jUser = Arg(args, "--user",    "-u")  ?? "neo4j";
    var neo4jPass = Arg(args, "--password","-p")  ?? "password";
    var exportDir = Arg(args, "--export",  "-e");
    var clear     = args.Contains("--clear");

    Banner();
    Console.WriteLine($"  Solution : {solution}");
    Console.WriteLine($"  Neo4j    : {neo4jUri}");
    if (exportDir != null)
        Console.WriteLine($"  Export   : {exportDir}");
    Console.WriteLine();

    // 1. Analyse
    var analyzer = new SolutionAnalyzer();
    var model    = await analyzer.AnalyzeAsync(solution);

    // 2. Write graph
    Console.WriteLine("\nWriting to Neo4j...");
    await using var writer = new GraphWriter(neo4jUri, neo4jUser, neo4jPass);
    if (clear) { Console.WriteLine("  Clearing existing graph..."); await writer.ClearAsync(); }
    await writer.WriteModelAsync(model);

    // 3. Export context files + inject AI rules into the project root
    var exporter    = new ContextExporter();
    var projectRoot = Path.GetDirectoryName(Path.GetFullPath(solution)) ?? ".";

    Console.WriteLine("\nExporting context files...");
    if (exportDir != null)
        await exporter.ExportAsync(model, exportDir);

    await exporter.InjectAiRulesAsync(model, projectRoot);

    // 4. Summary
    var proj = model.Classes.Where(c => !c.IsSystem).ToList();
    Console.WriteLine("\n── Done ─────────────────────────────────────────");
    Console.WriteLine($"  Project classes : {proj.Count}");
    Console.WriteLine($"  Methods         : {model.Methods.Count(m => proj.Any(c => c.FullName == m.ClassFullName))}");
    Console.WriteLine($"  Relationships   : {model.Relationships.Count}");
    Console.WriteLine($"  API endpoints   : {model.Methods.Count(m => m.IsEndpoint)}");
    if (model.Patterns.Any())
        Console.WriteLine($"  Patterns        : {string.Join(", ", model.Patterns.Select(p => p.Name))}");
    Console.WriteLine();
    Console.WriteLine("  Neo4j Browser   : http://localhost:7474");
    if (exportDir != null)
        Console.WriteLine($"  Context files   : {exportDir}");
    Console.WriteLine();

    if (model.Patterns.Any(p => p.Name == "God Class Warning"))
    {
        var godPattern = model.Patterns.First(p => p.Name == "God Class Warning");
        Console.WriteLine("  ⚠  God class warning:");
        foreach (var e in godPattern.Evidence) Console.WriteLine($"     {e}");
        Console.WriteLine();
    }
}

static async Task RunServeAsync(string[] args)
{
    var neo4jUri  = Arg(args, "--neo4j",   "-n") ?? "bolt://localhost:7687";
    var neo4jUser = Arg(args, "--user",    "-u") ?? "neo4j";
    var neo4jPass = Arg(args, "--password","-p") ?? "password";
    var port      = int.TryParse(Arg(args, "--port", "-P"), out var p) ? p : 5050;

    await CortexMcpServer.RunAsync(neo4jUri, neo4jUser, neo4jPass, port);
}

// ── Helpers ───────────────────────────────────────────────────────────────────

static string? Arg(string[] args, string name, string? shortName = null)
{
    for (int i = 0; i < args.Length - 1; i++)
        if (args[i] == name || (shortName != null && args[i] == shortName))
            return args[i + 1];
    return null;
}

static string Abort(string msg) { Console.Error.WriteLine($"Error: {msg}"); Environment.Exit(1); return ""; }

static void Banner()
{
    Console.WriteLine("╔══════════════════════════════╗");
    Console.WriteLine("║   Cortex — Code Intelligence ║");
    Console.WriteLine("╚══════════════════════════════╝");
    Console.WriteLine();
}

static void PrintHelp()
{
    Banner();
    Console.WriteLine("COMMANDS");
    Console.WriteLine("  analyze   Analyse a C# solution and write to Neo4j");
    Console.WriteLine("  serve     Start the MCP server for AI agent access");
    Console.WriteLine();
    Console.WriteLine("ANALYZE OPTIONS");
    Console.WriteLine("  -s, --solution   Path to .sln file  (required)");
    Console.WriteLine("  -n, --neo4j      Neo4j URI           (default: bolt://localhost:7687)");
    Console.WriteLine("  -u, --user       Neo4j username      (default: neo4j)");
    Console.WriteLine("  -p, --password   Neo4j password      (default: password)");
    Console.WriteLine("  -e, --export     Directory to write CORTEX.md + QUERIES.md + JSON");
    Console.WriteLine("      --clear      Wipe the graph before writing");
    Console.WriteLine();
    Console.WriteLine("SERVE OPTIONS");
    Console.WriteLine("  -n, --neo4j      Neo4j URI           (default: bolt://localhost:7687)");
    Console.WriteLine("  -u, --user       Neo4j username      (default: neo4j)");
    Console.WriteLine("  -p, --password   Neo4j password      (default: password)");
    Console.WriteLine();
    Console.WriteLine("EXAMPLES");
    Console.WriteLine("  cortex analyze -s ./MyApp.sln --clear -e ./cortex-out");
    Console.WriteLine("  cortex serve");
    Console.WriteLine();
    Console.WriteLine("QUERY TOOLS EXPOSED TO AI AGENTS (serve mode)");
    Console.WriteLine("  GetArchitectureOverview   TraceCallChain");
    Console.WriteLine("  FindClass                 GetHotspots");
    Console.WriteLine("  GetDependencies           ListEndpoints");
    Console.WriteLine("  GetDependents             RunQuery");
}

namespace Cortex_MVP;

using ModelContextProtocol.AspNetCore;
using Neo4j.Driver;

public static class CortexMcpServer
{
    public static async Task RunAsync(string neo4jUri, string user, string password, int port = 5050)
    {
        var builder = WebApplication.CreateBuilder();

        builder.Services.AddSingleton<IDriver>(
            _ => GraphDatabase.Driver(neo4jUri, AuthTokens.Basic(user, password)));

        builder.Services
            .AddMcpServer()
            .WithHttpTransport()
            .WithTools<CortexTools>();

        builder.WebHost.UseUrls($"http://localhost:{port}");

        var app = builder.Build();
        app.MapMcp("/sse");

        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║   Cortex MCP Server — HTTP mode          ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine($"  Listening at : http://localhost:{port}/sse");
        Console.WriteLine($"  Neo4j        : {neo4jUri}");
        Console.WriteLine();
        Console.WriteLine("  Point your AI tool at:");
        Console.WriteLine($"    Claude Code : claude mcp add --transport sse cortex http://localhost:{port}/sse");
        Console.WriteLine($"    Cursor      : add URL http://localhost:{port}/sse in MCP settings");
        Console.WriteLine();
        Console.WriteLine("  Press Ctrl+C to stop.");
        Console.WriteLine();

        await app.RunAsync();
    }
}

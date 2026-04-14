namespace Cortex_MVP;

public static class LayerResolver
{
    // Order matters — first match wins
    private static readonly (string Token, string Layer)[] NamespaceRules =
    [
        ("Controller",    "API"),
        (".API.",         "API"),
        (".Api.",         "API"),
        (".Web.",         "API"),
        (".Application.", "Application"),
        (".Services.",    "Application"),
        (".Service.",     "Application"),
        (".Handlers.",    "Application"),
        (".Commands.",    "Application"),
        (".Queries.",     "Application"),
        (".Validators.",  "Application"),
        (".Models.",      "Application"),
        (".Dtos.",        "Application"),
        (".Dto.",         "Application"),
        (".Domain.",      "Domain"),
        (".Entities.",    "Domain"),
        (".Entity.",      "Domain"),
        (".Aggregates.",  "Domain"),
        (".ValueObjects.","Domain"),
        (".Events.",      "Domain"),
        (".Infrastructure.", "Infrastructure"),
        (".Persistence.", "Infrastructure"),
        (".Repositories.","Infrastructure"),
        (".Repository.",  "Infrastructure"),
        (".Data.",        "Infrastructure"),
        (".Tests.",       "Tests"),
        (".Test.",        "Tests"),
        (".Testing.",     "Tests"),
        (".Specs.",       "Tests"),
    ];

    public static string FromNamespace(string ns)
    {
        foreach (var (token, layer) in NamespaceRules)
            if (ns.Contains(token, StringComparison.OrdinalIgnoreCase))
                return layer;
        return "Other";
    }

    public static bool IsExternalPath(string filePath, string solutionRoot) =>
        !string.IsNullOrEmpty(filePath) &&
        !filePath.StartsWith(solutionRoot, StringComparison.OrdinalIgnoreCase);
}

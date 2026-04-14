namespace Cortex_MVP;

public record ClassNode(
    string Name,
    string FullName,
    string Namespace,
    string FilePath,
    string Layer,
    bool IsInterface,
    bool IsAbstract,
    bool IsSystem,
    List<string> Attributes,
    ClassRole Role
);

public record MethodNode(
    string FullName,
    string Name,
    string ClassFullName,
    string ReturnType,
    bool IsAsync,
    bool IsEndpoint,
    string? HttpMethod,
    string? Route
);

public record FolderNode(string Name, string FullPath);

public record Relationship(string FromId, string ToId, RelationshipType Type);

public record DetectedPattern(string Name, string Description, List<string> Evidence);

public enum RelationshipType
{
    Extends,
    Implements,
    Injects,
    Calls,
    Declares,
    InFolder,
}

public enum ClassRole
{
    Controller,
    Service,
    Repository,
    Entity,
    Dto,
    Validator,
    Handler,
    Module,
    Interface,
    System,
    Other,
}

public class GraphModel
{
    public string SolutionName { get; set; } = "";
    public string SolutionPath { get; set; } = "";
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

    public List<ClassNode> Classes { get; } = new();
    public List<MethodNode> Methods { get; } = new();
    public List<FolderNode> Folders { get; } = new();
    public List<Relationship> Relationships { get; } = new();
    public List<DetectedPattern> Patterns { get; } = new();

    private readonly HashSet<string> _classFullNames = new();
    private readonly HashSet<string> _methodFullNames = new();
    private readonly HashSet<(string, string, RelationshipType)> _relKeys = new();

    public bool AddClass(ClassNode node)
    {
        if (string.IsNullOrWhiteSpace(node.FullName)) return false;
        if (!_classFullNames.Add(node.FullName)) return false;
        Classes.Add(node);
        return true;
    }

    public bool AddMethod(MethodNode node)
    {
        if (string.IsNullOrWhiteSpace(node.FullName)) return false;
        if (!_methodFullNames.Add(node.FullName)) return false;
        Methods.Add(node);
        return true;
    }

    public void AddRelationship(string from, string to, RelationshipType type)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)) return;
        if (from == to) return;
        if (_relKeys.Add((from, to, type)))
            Relationships.Add(new Relationship(from, to, type));
    }
}

namespace Cortex_MVP;

public static class ClassRoleResolver
{
    public static ClassRole Resolve(string name, string ns, IEnumerable<string> attributes, bool isInterface)
    {
        if (isInterface) return ClassRole.Interface;

        var attrs = attributes.ToList();

        if (attrs.Any(a => a.Contains("ApiController") || a.Contains("Controller")) ||
            name.EndsWith("Controller"))
            return ClassRole.Controller;

        if (name.EndsWith("Repository") || name.EndsWith("Repo") ||
            ns.Contains("Repositories", StringComparison.OrdinalIgnoreCase))
            return ClassRole.Repository;

        if (name.EndsWith("Service"))
            return ClassRole.Service;

        if (name.EndsWith("Handler") ||
            attrs.Any(a => a.Contains("RequestHandler")))
            return ClassRole.Handler;

        if (name.EndsWith("Validator") ||
            attrs.Any(a => a.Contains("AbstractValidator")))
            return ClassRole.Validator;

        if (name.EndsWith("Module"))
            return ClassRole.Module;

        if (name.EndsWith("Dto") || name.EndsWith("Request") ||
            name.EndsWith("Response") || name.EndsWith("ViewModel") ||
            ns.Contains("Dtos", StringComparison.OrdinalIgnoreCase) ||
            ns.Contains("Models", StringComparison.OrdinalIgnoreCase))
            return ClassRole.Dto;

        if (name.EndsWith("Entity") || name.EndsWith("Aggregate") ||
            ns.Contains("Entities", StringComparison.OrdinalIgnoreCase) ||
            ns.Contains("Domain", StringComparison.OrdinalIgnoreCase))
            return ClassRole.Entity;

        return ClassRole.Other;
    }
}

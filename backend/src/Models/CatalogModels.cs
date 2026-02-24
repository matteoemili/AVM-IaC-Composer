namespace IaCComposer.Models;

/// <summary>
/// A single parameter schema entry for an AVM module.
/// </summary>
public class ParameterSchema
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = "string";
    public bool Required { get; init; }
    public object? DefaultValue { get; init; }
    public List<object> AllowedValues { get; init; } = [];
    public string Description { get; init; } = string.Empty;
}

/// <summary>
/// An entry from the AVM module catalog (parsed from local checkout).
/// </summary>
public class WorkloadModule
{
    public string Id { get; init; } = string.Empty;          // e.g. "avm/res/compute/virtual-machine"
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public bool IsRegionLocked { get; init; }
    public string ReadmeUrl { get; init; } = string.Empty;
    public string MainUrl { get; init; } = string.Empty;
    public List<ParameterSchema> Parameters { get; init; } = [];
}

/// <summary>
/// Response envelope for GET /catalog.
/// </summary>
public class CatalogListResponse
{
    public List<WorkloadModule> Items { get; init; } = [];
}

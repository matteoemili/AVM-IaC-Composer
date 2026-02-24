namespace IaCComposer.Models;

/// <summary>
/// A module instance placed inside a composition (user-selected + configured).
/// </summary>
public class ModuleInstance
{
    public string InstanceId { get; init; } = Guid.NewGuid().ToString();
    public string ModuleId { get; init; } = string.Empty;         // FK -> WorkloadModule.Id
    public string DisplayName { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
    public Dictionary<string, object?> ParameterValues { get; init; } = [];
    public Position Position { get; init; } = new();
    public List<DependencyLink> Links { get; init; } = [];
}

/// <summary>
/// Canvas/list position helper.
/// </summary>
public class Position
{
    public double X { get; init; }
    public double Y { get; init; }
}

/// <summary>
/// A directed dependency edge between two module instances.
/// </summary>
public class DependencyLink
{
    public string TargetInstanceId { get; init; } = string.Empty;
    public Dictionary<string, string> BindingMap { get; init; } = [];   // consumer param -> provider output key
}

/// <summary>
/// Top-level composition (the "stack" the user is building).
/// </summary>
public class Composition
{
    public string CompositionId { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; } = "My Stack";
    public string Description { get; init; } = string.Empty;
    public List<ModuleInstance> Modules { get; init; } = [];
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
    public CompositionValidationResult? Validation { get; set; }
}

/// <summary>
/// Aggregate validation result for a composition.
/// </summary>
public class CompositionValidationResult
{
    public ValidationStatus Status { get; init; }
    public List<ValidationIssue> Issues { get; init; } = [];
}

public enum ValidationStatus
{
    Valid,
    Warnings,
    Blocked
}

/// <summary>
/// A single validation issue (error or warning).
/// </summary>
public class ValidationIssue
{
    public string Code { get; init; } = string.Empty;        // e.g. MISSING_PARAM, NAME_CONFLICT
    public string Message { get; init; } = string.Empty;
    public string? InstanceId { get; init; }
    public string? Field { get; init; }
    public IssueSeverity Severity { get; init; }
}

public enum IssueSeverity
{
    Error,
    Warning
}

/// <summary>
/// Request body for POST /export (and POST /validate).
/// </summary>
public class ExportRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public List<ModuleInstance> Modules { get; init; } = [];
}

/// <summary>
/// Azure Table Storage entity for persisting a composition.
/// </summary>
public class CompositionRecord
{
    public string PartitionKey { get; set; } = "default";   // tenant/user placeholder
    public string RowKey { get; set; } = string.Empty;       // compositionId
    public string Name { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;      // JSON-serialised Composition
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
}

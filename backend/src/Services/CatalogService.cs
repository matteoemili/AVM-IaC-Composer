using System.Text.Json;
using System.Text.RegularExpressions;
using IaCComposer.Models;

namespace IaCComposer.Services;

/// <summary>
/// Reads AVM module metadata from a local sparse git checkout of
/// Azure/bicep-registry-modules at the path configured via AVM:RepoPath.
///
/// Catalog entries are lazily loaded from disk on each call; a future
/// enhancement could cache them in Azure Table Storage (CatalogCacheEntry).
/// </summary>
public class CatalogService
{
    private readonly string _repoPath;
    private readonly ILogger<CatalogService> _logger;

    // avm/res lives under this sub-path inside the repo root
    private const string AvmResSubPath = "avm/res";

    public CatalogService(IConfiguration configuration, ILogger<CatalogService> logger)
    {
        _repoPath = configuration["AVM:RepoPath"] ?? string.Empty;
        _logger = logger;
    }

    /// <summary>
    /// Returns all discoverable AVM modules.
    /// Applies optional text search (q) and category filter.
    /// </summary>
    public async Task<List<WorkloadModule>> GetAllAsync(
        string? q = null,
        string? category = null,
        int limit = 50,
        CancellationToken ct = default)
    {
        var modules = await LoadFromDiskAsync(ct);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.ToLowerInvariant();
            modules = modules
                .Where(m => m.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                         || m.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                         || m.Id.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
            modules = modules.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        return modules.Take(limit).ToList();
    }

    /// <summary>Returns a single module by its id path, or null.</summary>
    public async Task<WorkloadModule?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var all = await LoadFromDiskAsync(ct);
        return all.FirstOrDefault(m => m.Id == id);
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private async Task<List<WorkloadModule>> LoadFromDiskAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_repoPath) || !Directory.Exists(_repoPath))
        {
            _logger.LogWarning(
                "AVM repo path '{Path}' is not configured or does not exist. " +
                "Run backend/scripts/avm-sync.sh to initialise the checkout.", _repoPath);
            return GetSampleModules();   // return well-known samples when repo absent
        }

        var avmResPath = Path.Combine(_repoPath, AvmResSubPath);
        if (!Directory.Exists(avmResPath))
        {
            _logger.LogWarning("avm/res sub-directory not found at '{Path}'.", avmResPath);
            return GetSampleModules();
        }

        var modules = new List<WorkloadModule>();

        // Each category is a top-level directory under avm/res (e.g. compute, network…)
        foreach (var categoryDir in Directory.EnumerateDirectories(avmResPath))
        {
            var categoryName = Path.GetFileName(categoryDir);

            // Each module is a sub-directory inside the category folder
            foreach (var moduleDir in Directory.EnumerateDirectories(categoryDir))
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var module = await ParseModuleDirAsync(moduleDir, categoryName, ct);
                    if (module is not null)
                        modules.Add(module);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Skipping module directory '{Dir}'.", moduleDir);
                }
            }
        }

        return modules;
    }

    private async Task<WorkloadModule?> ParseModuleDirAsync(
        string moduleDir, string category, CancellationToken ct)
    {
        var moduleName = Path.GetFileName(moduleDir);

        // Build the canonical id: "avm/res/<category>/<module>"
        var id = $"avm/res/{category}/{moduleName}";

        // --- version ---
        var version = await ResolveVersionAsync(moduleDir, ct);

        // --- description from README ---
        var description = await ReadReadmeDescriptionAsync(moduleDir, ct);

        // --- parameters ---
        var parameters = await ExtractParametersAsync(moduleDir, ct);

        // Build a human-friendly display name (kebab-case → Title Case)
        var displayName = string.Join(" ", moduleName.Split('-')
            .Select(w => char.ToUpper(w[0]) + w[1..]));

        return new WorkloadModule
        {
            Id = id,
            Name = displayName,
            Description = description,
            Version = version,
            Category = category,
            Parameters = parameters,
            IsRegionLocked = IsRegionLocked(parameters),
            ReadmeUrl = $"https://github.com/Azure/bicep-registry-modules/tree/main/{id}/README.md",
            MainUrl = $"https://github.com/Azure/bicep-registry-modules/tree/main/{id}/main.bicep"
        };
    }

    // ---- version resolution --------------------------------------------------

    private static async Task<string> ResolveVersionAsync(string moduleDir, CancellationToken ct)
    {
        // Check for version.json  (some modules ship this)
        var versionFile = Path.Combine(moduleDir, "version.json");
        if (File.Exists(versionFile))
        {
            var json = await File.ReadAllTextAsync(versionFile, ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("version", out var v))
                return v.GetString() ?? "0.1.0";
        }

        // Fall back to CHANGELOG / git tag heuristic; default to 0.1.0
        return "0.1.0";
    }

    // ---- README description --------------------------------------------------

    private static async Task<string> ReadReadmeDescriptionAsync(string moduleDir, CancellationToken ct)
    {
        var readme = Path.Combine(moduleDir, "README.md");
        if (!File.Exists(readme)) return string.Empty;

        using var reader = new StreamReader(readme);
        while (!reader.EndOfStream)
        {
            ct.ThrowIfCancellationRequested();
            var line = await reader.ReadLineAsync(ct) ?? string.Empty;
            // First non-heading, non-empty line is usually the description
            if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith('#'))
                return line.Trim().TrimEnd('.');
        }

        return string.Empty;
    }

    // ---- parameter extraction ------------------------------------------------

    private static async Task<List<ParameterSchema>> ExtractParametersAsync(
        string moduleDir, CancellationToken ct)
    {
        // Prefer main.json (compiled ARM template) for reliable metadata
        var mainJson = Path.Combine(moduleDir, "main.json");
        if (File.Exists(mainJson))
            return await ParseMainJsonAsync(mainJson, ct);

        // Fall back to lightweight regex parse of main.bicep
        var mainBicep = Path.Combine(moduleDir, "main.bicep");
        if (File.Exists(mainBicep))
            return await ParseMainBicepAsync(mainBicep, ct);

        return [];
    }

    private static async Task<List<ParameterSchema>> ParseMainJsonAsync(
        string path, CancellationToken ct)
    {
        var json = await File.ReadAllTextAsync(path, ct);
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("parameters", out var paramsEl))
            return [];

        var result = new List<ParameterSchema>();
        foreach (var prop in paramsEl.EnumerateObject())
        {
            var paramEl = prop.Value;
            var type = paramEl.TryGetProperty("type", out var t) ? t.GetString() ?? "string" : "string";
            var hasDefault = paramEl.TryGetProperty("defaultValue", out var defEl);
            var description = string.Empty;
            if (paramEl.TryGetProperty("metadata", out var meta) &&
                meta.TryGetProperty("description", out var desc))
                description = desc.GetString() ?? string.Empty;

            var allowedValues = new List<object>();
            if (paramEl.TryGetProperty("allowedValues", out var av))
                foreach (var item in av.EnumerateArray())
                    allowedValues.Add(item.ToString());

            result.Add(new ParameterSchema
            {
                Name = prop.Name,
                Type = type,
                Required = !hasDefault,
                DefaultValue = hasDefault ? defEl.ToString() : null,
                AllowedValues = allowedValues,
                Description = description
            });
        }

        return result;
    }

    private static readonly Regex BicepParamRegex = new(
        @"^@(?<decorator>[^\n]+)\n(?:@[^\n]+\n)*param\s+(?<name>\w+)\s+(?<type>\w+)(?:\s*=\s*(?<default>[^\n]+))?",
        RegexOptions.Multiline | RegexOptions.Compiled);

    private static async Task<List<ParameterSchema>> ParseMainBicepAsync(
        string path, CancellationToken ct)
    {
        var content = await File.ReadAllTextAsync(path, ct);
        var result = new List<ParameterSchema>();

        // Simpler line-by-line parse
        var lines = content.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith("param ")) continue;

            // param <name> <type> [= <default>]
            var parts = trimmed["param ".Length..].Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            var name = parts[0];
            var type = parts[1];
            var hasDefault = parts.Length > 2 && parts[2].Contains('=');
            var defaultVal = hasDefault ? parts[2].Split('=', 2)[1].Trim() : null;

            result.Add(new ParameterSchema
            {
                Name = name,
                Type = type,
                Required = !hasDefault,
                DefaultValue = defaultVal
            });
        }

        return result;
    }

    // ---- helpers -------------------------------------------------------------

    /// <summary>
    /// A module is region-locked if it exposes a required 'location' parameter with no default.
    /// </summary>
    private static bool IsRegionLocked(List<ParameterSchema> parameters) =>
        parameters.Any(p =>
            p.Name.Equals("location", StringComparison.OrdinalIgnoreCase) && p.Required);

    // ---- sample data (used when no local checkout is present) ----------------

    private static List<WorkloadModule> GetSampleModules() =>
    [
        new WorkloadModule
        {
            Id = "avm/res/compute/virtual-machine",
            Name = "Virtual Machine",
            Description = "Deploys an Azure Virtual Machine with managed disks",
            Version = "0.5.3",
            Category = "compute",
            IsRegionLocked = true,
            Parameters =
            [
                new() { Name = "location", Type = "string", Required = true, Description = "Azure region" },
                new() { Name = "adminUsername", Type = "string", Required = true, Description = "VM admin username" },
                new() { Name = "vmSize", Type = "string", Required = false, DefaultValue = "Standard_D2s_v3", Description = "VM SKU" }
            ]
        },
        new WorkloadModule
        {
            Id = "avm/res/network/virtual-network",
            Name = "Virtual Network",
            Description = "Deploys an Azure Virtual Network with configurable subnets",
            Version = "0.2.1",
            Category = "network",
            IsRegionLocked = true,
            Parameters =
            [
                new() { Name = "location", Type = "string", Required = true, Description = "Azure region" },
                new() { Name = "addressPrefixes", Type = "array", Required = true, Description = "CIDR address spaces" },
                new() { Name = "name", Type = "string", Required = true, Description = "VNet resource name" }
            ]
        },
        new WorkloadModule
        {
            Id = "avm/res/storage/storage-account",
            Name = "Storage Account",
            Description = "Deploys an Azure Storage Account",
            Version = "0.3.0",
            Category = "storage",
            IsRegionLocked = true,
            Parameters =
            [
                new() { Name = "location", Type = "string", Required = true, Description = "Azure region" },
                new() { Name = "name", Type = "string", Required = true, Description = "Storage account name (3–24 lowercase alphanumeric)" },
                new() { Name = "skuName", Type = "string", Required = false, DefaultValue = "Standard_LRS", AllowedValues = ["Standard_LRS","Standard_GRS","Premium_LRS"], Description = "Storage SKU" }
            ]
        },
        new WorkloadModule
        {
            Id = "avm/res/key-vault/vault",
            Name = "Key Vault",
            Description = "Deploys an Azure Key Vault",
            Version = "0.4.0",
            Category = "key-vault",
            IsRegionLocked = true,
            Parameters =
            [
                new() { Name = "location", Type = "string", Required = true, Description = "Azure region" },
                new() { Name = "name", Type = "string", Required = true, Description = "Key Vault resource name" },
                new() { Name = "sku", Type = "string", Required = false, DefaultValue = "standard", AllowedValues = ["standard","premium"], Description = "Key Vault SKU" }
            ]
        },
        new WorkloadModule
        {
            Id = "avm/res/app/container-app",
            Name = "Container App",
            Description = "Deploys an Azure Container App",
            Version = "0.1.2",
            Category = "app",
            IsRegionLocked = true,
            Parameters =
            [
                new() { Name = "location", Type = "string", Required = true, Description = "Azure region" },
                new() { Name = "name", Type = "string", Required = true, Description = "Container App name" },
                new() { Name = "containerImage", Type = "string", Required = true, Description = "Docker image to deploy" }
            ]
        }
    ];
}

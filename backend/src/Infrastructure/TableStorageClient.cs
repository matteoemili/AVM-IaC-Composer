using Azure.Data.Tables;

namespace IaCComposer.Infrastructure;

/// <summary>
/// Bootstraps and exposes Azure Table Storage clients for the application tables.
/// </summary>
public class TableStorageClient
{
    private readonly TableServiceClient _serviceClient;
    private const string CatalogTable = "catalogcache";
    private const string CompositionsTable = "compositions";

    public TableStorageClient(IConfiguration configuration)
    {
        var connectionString = configuration["TableStorage:ConnectionString"]
            ?? "UseDevelopmentStorage=true";
        _serviceClient = new TableServiceClient(connectionString);
    }

    /// <summary>
    /// Ensures both application tables exist. Called during app startup.
    /// </summary>
    public async Task EnsureTablesExistAsync(CancellationToken ct = default)
    {
        await _serviceClient.CreateTableIfNotExistsAsync(CatalogTable, ct);
        await _serviceClient.CreateTableIfNotExistsAsync(CompositionsTable, ct);
    }

    public TableClient GetCatalogTable() => _serviceClient.GetTableClient(CatalogTable);
    public TableClient GetCompositionsTable() => _serviceClient.GetTableClient(CompositionsTable);
}

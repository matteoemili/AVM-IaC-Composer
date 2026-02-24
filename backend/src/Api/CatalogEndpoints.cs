using IaCComposer.Models;
using IaCComposer.Services;

namespace IaCComposer.Api;

/// <summary>
/// Registers GET /catalog and GET /catalog/{id} Minimal API endpoints.
/// </summary>
public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/catalog").WithTags("Catalog");

        // GET /api/catalog?q=...&category=...&limit=50
        group.MapGet("/", async (
            string? q,
            string? category,
            int? limit,
            CatalogService catalog,
            CancellationToken ct) =>
        {
            var items = await catalog.GetAllAsync(q, category, limit ?? 50, ct);
            return Results.Ok(new CatalogListResponse { Items = items });
        })
        .WithName("GetCatalog")
        .WithSummary("List AVM catalog modules")
        .Produces<CatalogListResponse>();

        // GET /api/catalog/{id}   (id is URL-encoded path like "avm/res/compute/virtual-machine")
        group.MapGet("/{**id}", async (
            string id,
            CatalogService catalog,
            CancellationToken ct) =>
        {
            var module = await catalog.GetByIdAsync(id, ct);
            return module is not null
                ? Results.Ok(module)
                : Results.NotFound(new { code = "NOT_FOUND", message = $"Module '{id}' not found." });
        })
        .WithName("GetCatalogModule")
        .WithSummary("Get a specific AVM module")
        .Produces<WorkloadModule>()
        .Produces(404);

        return app;
    }
}

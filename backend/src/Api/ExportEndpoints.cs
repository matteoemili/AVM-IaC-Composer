using IaCComposer.Models;
using IaCComposer.Services;

namespace IaCComposer.Api;

/// <summary>
/// Registers POST /export Minimal API endpoint.
/// Returns a ZIP attachment containing main.bicep + parameters.json.
/// </summary>
public static class ExportEndpoints
{
    public static IEndpointRouteBuilder MapExportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api").WithTags("Export");

        // POST /api/export
        group.MapPost("/export", async (
            ExportRequest request,
            ExportService exporter,
            ILogger<ExportService> logger,
            CancellationToken ct) =>
        {
            if (request.Modules.Count == 0)
            {
                return Results.BadRequest(new
                {
                    code = "EMPTY_COMPOSITION",
                    message = "At least one module must be present in the composition."
                });
            }

            var (stream, fileName) = await exporter.BuildAsync(request, ct);

            return Results.File(
                fileStream: stream,
                contentType: "application/zip",
                fileDownloadName: fileName);
        })
        .WithName("ExportStack")
        .WithSummary("Generate and download a deployable stack ZIP bundle")
        .Accepts<ExportRequest>("application/json")
        .Produces(200)
        .Produces(400);

        return app;
    }
}

using System.Text.Json.Serialization;
using IaCComposer.Api;
using IaCComposer.Infrastructure;
using IaCComposer.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── Logging ────────────────────────────────────────────────────────────────
builder.Logging
    .ClearProviders()
    .AddConsole()
    .AddDebug();

// ─── JSON options ────────────────────────────────────────────────────────────
builder.Services.ConfigureHttpJsonOptions(opts =>
{
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    opts.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    opts.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

// ─── CORS ────────────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(opts =>
{
    opts.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ─── OpenAPI / Swagger ───────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "IaCComposer API", Version = "v1" });
});

// ─── Application Services ────────────────────────────────────────────────────
builder.Services.AddSingleton<TableStorageClient>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<ExportService>();

// ─── Problem Details (RFC 7807) ───────────────────────────────────────────────
builder.Services.AddProblemDetails();

var app = builder.Build();

// ─── Table Storage initialisation ───────────────────────────────────────────
// Best-effort: if Table Storage is unavailable (no Azurite) we warn and continue
try
{
    using var scope = app.Services.CreateScope();
    var ts = scope.ServiceProvider.GetRequiredService<TableStorageClient>();
    await ts.EnsureTablesExistAsync();
    app.Logger.LogInformation("Table Storage tables verified.");
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex,
        "Table Storage is unavailable. Catalog and composition persistence will not work. " +
        "Start Azurite or set TableStorage:ConnectionString in appsettings.Development.json.");
}

// ─── Middleware pipeline ──────────────────────────────────────────────────────
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "IaCComposer v1");
        c.RoutePrefix = "swagger";
    });
}

// Global error handler → ProblemDetails JSON
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async ctx =>
    {
        var logger = ctx.RequestServices.GetRequiredService<ILogger<Program>>();
        var feature = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        if (feature?.Error is not null)
            logger.LogError(feature.Error, "Unhandled exception on {Method} {Path}",
                ctx.Request.Method, ctx.Request.Path);

        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(new
        {
            code = "INTERNAL_ERROR",
            message = app.Environment.IsDevelopment()
                ? feature?.Error?.Message ?? "An unexpected error occurred."
                : "An unexpected error occurred."
        });
    });
});

// ─── Endpoint mapping ────────────────────────────────────────────────────────
app.MapCatalogEndpoints();
app.MapExportEndpoints();

// Health check
app.MapGet("/health", () => Results.Ok(new { status = "healthy", utc = DateTime.UtcNow }))
   .WithTags("Health");

app.Run();

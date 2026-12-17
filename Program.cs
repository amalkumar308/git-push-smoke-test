using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
var postgres = builder.Configuration.GetConnectionString("Postgres");
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "railway-smoke-test" }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/ready", async (CancellationToken aborted) =>
{
    if (string.IsNullOrWhiteSpace(postgres))
        return Results.Ok(new { status = "ready", postgres = "unconfigured" });

    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(aborted);
    timeout.CancelAfter(TimeSpan.FromSeconds(5));
    try
    {
        await using var connection = new NpgsqlConnection(postgres);
        await connection.OpenAsync(timeout.Token);
        await using var command = new NpgsqlCommand("SELECT 1", connection);
        await command.ExecuteScalarAsync(timeout.Token);
        return Results.Ok(new { status = "ready", postgres = "connected" });
    }
    catch (Exception ex) when (!aborted.IsCancellationRequested &&
        ex is NpgsqlException or ArgumentException or InvalidOperationException
            or TimeoutException or OperationCanceledException or FormatException or OverflowException)
    {
        app.Logger.LogWarning("PostgreSQL readiness check failed: {ErrorType}", ex.GetType().Name);
        return Results.Json(new { status = "not ready", postgres = "failed" }, statusCode: 503);
    }
});

app.Run();

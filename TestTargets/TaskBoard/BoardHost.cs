using System.Collections.Concurrent;
using System.Net;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using TestTargets.TaskBoard.Contracts;

namespace TestTargets.TaskBoard;

/// <summary>A standalone API/UI on an OS-assigned IPv4 loopback port; each instance owns isolated data.</summary>
public sealed class BoardHost : IAsyncDisposable
{
    private readonly WebApplication _app;
    private int _disposed;

    private BoardHost(WebApplication app, string baseUrl)
    {
        _app = app;
        BaseUrl = baseUrl;
    }

    public string BaseUrl { get; }

    public Task WaitForShutdownAsync() => _app.WaitForShutdownAsync();

    public static async Task<BoardHost> StartAsync()
    {
        // Keep host endpoints independent of ASPNETCORE_URLS, user appsettings and machine configuration.
        var builder = WebApplication.CreateSlimBuilder(new WebApplicationOptions { Args = [] });
        builder.Configuration.Sources.Clear();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0, endpoint => endpoint.Protocols = HttpProtocols.Http1));
        var app = builder.Build();
        var items = new ConcurrentDictionary<int, BoardItem>();
        var nextId = 0;
        app.Use(async (context, next) =>
        {
            context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; script-src 'self' 'unsafe-inline'; connect-src 'self'; form-action 'self'; frame-ancestors 'none'";
            context.Response.Headers.XContentTypeOptions = "nosniff";
            await next(context);
        });
        app.MapGet("/", () => Results.Content(BoardHtml.Content, "text/html"));
        app.MapGet("/api/items", () => items.Values.OrderBy(item => item.Id).ToArray());
        app.MapGet("/api/items/{id:int}", (int id) => items.TryGetValue(id, out var item) ? Results.Ok(item) : Results.NotFound());
        app.MapPost("/api/items", (CreateItem request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 200)
            {
                return Results.BadRequest(new { error = "Title must contain 1–200 characters." });
            }
            var item = new BoardItem(Interlocked.Increment(ref nextId), request.Title.Trim());
            items[item.Id] = item;
            return Results.Created($"/api/items/{item.Id}", item);
        });
        app.MapDelete("/api/items/{id:int}", (int id) => items.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());
        try
        {
            await app.StartAsync();
            return new BoardHost(app, app.Urls.Single().TrimEnd('/') + "/");
        }
        catch
        {
            await app.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        try { await _app.StopAsync(); }
        finally { await _app.DisposeAsync(); }
    }
}

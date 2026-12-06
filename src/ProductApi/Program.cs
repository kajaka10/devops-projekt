using System.Net;
using ProductApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductCatalog>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Strona startowa: nazwa, wersja, autorzy i lista endpointów.
app.MapGet("/", () =>
{
    var authors = string.Join("", AppInfo.Authors.Select(a => $"<li>{WebUtility.HtmlEncode(a)}</li>"));
    var html = $$"""
        <!DOCTYPE html>
        <html lang="pl">
        <head>
          <meta charset="utf-8">
          <title>{{AppInfo.Name}}</title>
          <style>
            body { font-family: system-ui, sans-serif; max-width: 640px; margin: 48px auto; padding: 0 16px; color: #222; }
            code { background: #f2f2f2; padding: 2px 6px; border-radius: 4px; }
            .version { display: inline-block; background: #0b6; color: #fff; padding: 4px 10px; border-radius: 12px; font-weight: 600; }
          </style>
        </head>
        <body>
          <h1>{{AppInfo.Name}}</h1>
          <p>Projekt zaliczeniowy — Cykl życia oprogramowania i narzędzia DevOps</p>
          <p>Wersja: <span class="version">{{AppInfo.Version}}</span> (commit <code>{{AppInfo.Commit}}</code>)</p>
          <h2>Autorzy</h2>
          <ul>{{authors}}</ul>
          <h2>Endpointy</h2>
          <ul>
            <li><a href="/products"><code>/products</code></a> — lista produktów</li>
            <li><a href="/products/1"><code>/products/{id}</code></a> — jeden produkt</li>
            <li><a href="/version"><code>/version</code></a> — wersja aplikacji</li>
            <li><a href="/health"><code>/health</code></a> — stan aplikacji</li>
          </ul>
        </body>
        </html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/products", (ProductCatalog catalog, string? category) =>
    category is null ? catalog.GetAll() : catalog.GetByCategory(category));

app.MapGet("/products/{id:int}", (int id, ProductCatalog catalog) =>
    catalog.GetById(id) is { } product ? Results.Ok(product) : Results.NotFound());

app.MapGet("/version", () => new
{
    name = AppInfo.Name,
    version = AppInfo.Version,
    commit = AppInfo.Commit,
    authors = AppInfo.Authors,
});

app.MapHealthChecks("/health");

app.Run();

// Udostępnia klasę Program dla testów integracyjnych (WebApplicationFactory).
public partial class Program;

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductApi.Tests;

public class EndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Root_ReturnsHtmlWithAuthors()
    {
        var response = await _client.GetAsync("/");

        response.EnsureSuccessStatusCode();
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Wojciech Szlosek", body);
        Assert.Contains("Karol Wojtas", body);
    }

    [Fact]
    public async Task Products_ReturnsAllProducts()
    {
        var products = await _client.GetFromJsonAsync<List<Product>>("/products");

        Assert.NotNull(products);
        Assert.Equal(6, products.Count);
    }

    [Fact]
    public async Task Products_FilterByCategory_ReturnsOnlyThatCategory()
    {
        var products = await _client.GetFromJsonAsync<List<Product>>("/products?category=Peryferia");

        Assert.NotNull(products);
        Assert.Equal(3, products.Count);
        Assert.All(products, p => Assert.Equal("Peryferia", p.Category));
    }

    [Fact]
    public async Task ProductById_Existing_ReturnsProduct()
    {
        var product = await _client.GetFromJsonAsync<Product>("/products/1");

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
    }

    [Fact]
    public async Task ProductById_Missing_Returns404()
    {
        var response = await _client.GetAsync("/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Version_ReturnsNameAndVersion()
    {
        var info = await _client.GetFromJsonAsync<VersionInfo>("/version");

        Assert.NotNull(info);
        Assert.Equal("ProductApi", info.Name);
        Assert.False(string.IsNullOrWhiteSpace(info.Version));
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var body = await _client.GetStringAsync("/health");

        Assert.Equal("Healthy", body);
    }

    private sealed record VersionInfo(string Name, string Version, string Commit, string[] Authors);
}

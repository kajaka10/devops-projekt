namespace ProductApi.Tests;

public class ProductCatalogTests
{
    private readonly ProductCatalog _catalog = new();

    [Fact]
    public void GetAll_ReturnsAllProducts()
    {
        var products = _catalog.GetAll();

        Assert.Equal(6, products.Count);
    }

    [Fact]
    public void GetAll_ProductIdsAreUnique()
    {
        var ids = _catalog.GetAll().Select(p => p.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void GetById_ExistingId_ReturnsProduct()
    {
        var product = _catalog.GetById(2);

        Assert.NotNull(product);
        Assert.Equal("Mysz bezprzewodowa", product.Name);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNull()
    {
        Assert.Null(_catalog.GetById(999));
    }

    [Theory]
    [InlineData("Peryferia", 3)]
    [InlineData("peryferia", 3)]
    [InlineData("Audio", 1)]
    [InlineData("Nieistniejąca", 0)]
    public void GetByCategory_FiltersIgnoringCase(string category, int expectedCount)
    {
        Assert.Equal(expectedCount, _catalog.GetByCategory(category).Count);
    }

    [Fact]
    public void TotalValue_SumsAllPrices()
    {
        Assert.Equal(6435.49m, _catalog.TotalValue());
    }

    [Fact]
    public void AllProducts_HavePositivePrice()
    {
        Assert.All(_catalog.GetAll(), p => Assert.True(p.Price > 0, $"{p.Name} ma cenę {p.Price}"));
    }
}

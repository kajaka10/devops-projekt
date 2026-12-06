namespace ProductApi;

/// <summary>Prosty katalog produktów trzymany w pamięci.</summary>
public sealed class ProductCatalog
{
    private readonly IReadOnlyList<Product> _products =
    [
        new(1, "Klawiatura mechaniczna", "Peryferia", 349.99m),
        new(2, "Mysz bezprzewodowa", "Peryferia", 129.00m),
        new(3, "Monitor 27\"", "Monitory", 1199.00m),
        new(4, "Laptop 14\"", "Komputery", 4299.00m),
        new(5, "Słuchawki z mikrofonem", "Audio", 259.50m),
        new(6, "Kamera internetowa", "Peryferia", 199.00m),
    ];

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Product> GetByCategory(string category) =>
        _products
            .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public decimal TotalValue() => _products.Sum(p => p.Price);
}

namespace ProductApi;

/// <summary>Produkt w katalogu sklepu.</summary>
public sealed record Product(int Id, string Name, string Category, decimal Price);

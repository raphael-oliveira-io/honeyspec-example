namespace Prices;

/// <summary>All the supermarkets and products, with the prices each supermarket has for the products it sells.</summary>
public sealed record PriceList(IReadOnlyList<Supermarket> Supermarkets, IReadOnlyList<Product> Products);

public sealed record Supermarket(string Id, string Name);

/// <summary>One exact item. A supermarket that doesn't sell it has no entry in <paramref name="Prices"/>.</summary>
public sealed record Product(string Id, string Name, IReadOnlyList<PriceEntry> Prices);

/// <summary>
/// The regular price of a product at one supermarket, in euros, with the promotional price beside it while there is one.
/// </summary>
public sealed record PriceEntry(string SupermarketId, decimal RegularPrice, decimal? PromotionalPrice = null);

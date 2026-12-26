namespace Shopping;

/// <summary>What the shopping list costs at one supermarket.</summary>
public sealed record SupermarketResult(Supermarket Supermarket, IReadOnlyList<Line> Lines)
{
    /// <summary>Covers only the products the supermarket sells.</summary>
    public decimal Total => Lines.Sum(line => line.LineTotal ?? 0);

    public int MissingProducts => Lines.Count(line => line.IsMissing);

    public bool IsComplete => MissingProducts == 0;
}

/// <summary>One product of the shopping list at one supermarket. It has no price when the supermarket doesn't sell it.</summary>
public sealed record Line(Product Product, int Quantity, PriceEntry? PriceEntry)
{
    public decimal? UnitPrice => PriceEntry?.UnitPrice;

    public bool IsMissing => PriceEntry is null;

    public decimal? LineTotal => UnitPrice * Quantity;
}

/// <summary>The supermarkets in the order the page shows them: complete ones first, then by fewest missing products and lowest total.</summary>
public sealed record Comparison(IReadOnlyList<SupermarketResult> Results)
{
    public bool HasCompleteSupermarket => Results.Any(result => result.IsComplete);

    /// <summary>Whether this is a complete supermarket with the lowest total. All that tie are the cheapest.</summary>
    public bool IsCheapest(SupermarketResult result) =>
        result.IsComplete && result.Total == Results.Where(other => other.IsComplete).Min(other => other.Total);

    /// <summary>Whether no supermarket, complete or not, sells the product for less. All that tie have the lowest price.</summary>
    public bool IsLowestPrice(Line line) =>
        line.UnitPrice is { } unitPrice && unitPrice == Results
            .SelectMany(result => result.Lines)
            .Where(other => other.Product.Id == line.Product.Id)
            .Min(other => other.UnitPrice);

    public static Comparison Compare(PriceList priceList, IReadOnlyList<ShoppingListEntry> shoppingList)
    {
        var products = priceList.Products.ToDictionary(product => product.Id);

        // OrderBy is stable, so ties keep the order of prices.json.
        return new([.. priceList.Supermarkets
            .Select(supermarket => new SupermarketResult(
                supermarket,
                [.. shoppingList.Select(entry => LineAt(supermarket, products[entry.ProductId], entry.Quantity))]))
            .OrderBy(result => result.MissingProducts)
            .ThenBy(result => result.Total)]);
    }

    private static Line LineAt(Supermarket supermarket, Product product, int quantity) =>
        new(product, quantity, product.Prices.SingleOrDefault(price => price.SupermarketId == supermarket.Id));
}

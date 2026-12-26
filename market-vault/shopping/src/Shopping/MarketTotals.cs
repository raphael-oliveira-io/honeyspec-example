namespace Shopping;

/// <summary>Works out what a shopping list costs at each supermarket and writes it as one HTML page.</summary>
public static class MarketTotals
{
    /// <summary>Writes the page, or returns every problem found and leaves the output path untouched.</summary>
    /// <returns>The problems, each naming the file or product concerned. Empty when the page was written.</returns>
    public static IReadOnlyList<string> Write(string pricesPath, string shoppingListPath, string outputPath)
    {
        var problems = new List<string>();
        var priceList = InputFile.Read<PriceList>(pricesPath, problems);
        var shoppingList = ShoppingListFile.Read(shoppingListPath, priceList, problems);
        if (priceList is null || shoppingList is null || problems.Count > 0)
        {
            return problems;
        }

        File.WriteAllText(outputPath, Page.Render(Comparison.Compare(priceList, shoppingList)));
        return [];
    }
}

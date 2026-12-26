using System.Globalization;

namespace Prices;

/// <summary>Finds the mistakes that must never reach <c>prices.json</c>.</summary>
internal static class PriceListValidation
{
    /// <summary>Returns every problem in the price list, or nothing when it is valid.</summary>
    public static IReadOnlyList<string> FindProblems(PriceList priceList)
    {
        var problems = new List<string>();

        problems.AddRange(FindRepeatedIds("Supermarket", priceList.Supermarkets.Select(supermarket => (supermarket.Id, supermarket.Name))));
        problems.AddRange(FindRepeatedIds("Product", priceList.Products.Select(product => (product.Id, product.Name))));

        foreach (var product in priceList.Products)
        {
            if (product.Prices.Count == 0)
            {
                problems.Add($"Product \"{product.Id}\" has no price at any supermarket.");
            }

            foreach (var atSupermarket in product.Prices.GroupBy(entry => entry.SupermarketId))
            {
                if (!priceList.Supermarkets.Any(supermarket => supermarket.Id == atSupermarket.Key))
                {
                    problems.Add($"Product \"{product.Id}\" has a price at supermarket \"{atSupermarket.Key}\", which is not listed.");
                }

                if (atSupermarket.Count() > 1)
                {
                    problems.Add($"Product \"{product.Id}\" has more than one price entry at supermarket \"{atSupermarket.Key}\".");
                }
            }

            foreach (var entry in product.Prices)
            {
                var where = $"Product \"{product.Id}\" at supermarket \"{entry.SupermarketId}\"";

                problems.AddRange(FindAmountProblems($"{where}: regular price", entry.RegularPrice));

                if (entry.PromotionalPrice is { } promotionalPrice)
                {
                    problems.AddRange(FindAmountProblems($"{where}: promotional price", promotionalPrice));

                    if (promotionalPrice >= entry.RegularPrice)
                    {
                        problems.Add($"{where}: promotional price {AsTyped(promotionalPrice)} is not lower than the regular price {AsTyped(entry.RegularPrice)}.");
                    }
                }
            }
        }

        return problems;
    }

    private static IEnumerable<string> FindAmountProblems(string label, decimal amount)
    {
        if (amount <= 0)
        {
            yield return $"{label} {AsTyped(amount)} is not greater than zero.";
        }

        if (amount.Scale > 2)
        {
            yield return $"{label} {AsTyped(amount)} has more than two decimal places.";
        }
    }

    // Shown as it is typed in C#, whatever the machine's language.
    private static string AsTyped(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);

    private static IEnumerable<string> FindRepeatedIds(string kind, IEnumerable<(string Id, string Name)> listed) =>
        from item in listed
        group $"\"{item.Name}\"" by item.Id into names
        where names.Count() > 1
        select $"{kind} id \"{names.Key}\" is used more than once: {string.Join(", ", names)}.";
}

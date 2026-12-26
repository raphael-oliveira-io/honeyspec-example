using System.Text.Json;

namespace Shopping;

/// <summary>One product to buy, and how many units of it.</summary>
public sealed record ShoppingListEntry(string ProductId, int Quantity);

/// <summary>Reads the shopping list and finds the mistakes in it.</summary>
public static class ShoppingListFile
{
    /// <summary>Reads the shopping list, adding every mistake to <paramref name="problems"/>.</summary>
    /// <param name="priceList">Null when it couldn't be read. Unknown products can't be found then, but everything else is still checked.</param>
    /// <returns>The entries without mistakes, or null when the file can't be read.</returns>
    public static IReadOnlyList<ShoppingListEntry>? Read(string path, PriceList? priceList, List<string> problems)
    {
        var entries = InputFile.Read<IReadOnlyList<FileEntry?>>(path, problems);
        if (entries is null)
        {
            return null;
        }

        if (entries.Count == 0)
        {
            problems.Add($"{path} is empty: add at least one product.");
        }

        foreach (var (index, entry) in entries.Index())
        {
            if (entry?.ProductId is null)
            {
                problems.Add($"{path}: entry {index + 1} has no productId.");
            }
        }

        var knownIds = priceList?.Products.Select(product => product.Id).ToHashSet();
        var shoppingList = new List<ShoppingListEntry>();
        foreach (var sameProduct in entries.OfType<FileEntry>().Where(entry => entry.ProductId is not null).GroupBy(entry => entry.ProductId!))
        {
            var productId = sameProduct.Key;
            if (knownIds?.Contains(productId) == false)
            {
                problems.Add($"\"{productId}\" is an unknown product: no product in the price list has this id.");
            }

            if (sameProduct.Count() > 1)
            {
                problems.Add($"\"{productId}\" is on the shopping list more than once.");
            }

            foreach (var entry in sameProduct)
            {
                if (WholeQuantity(entry.Quantity) is { } quantity)
                {
                    shoppingList.Add(new(productId, quantity));
                }
                else
                {
                    problems.Add($"\"{productId}\" has the quantity {entry.Quantity.GetRawText()}: it must be a whole number from 1 to {int.MaxValue}.");
                }
            }
        }

        return shoppingList;
    }

    /// <summary>The quantity, which is 1 if left out, or null when it isn't a whole number from 1 up.</summary>
    private static int? WholeQuantity(JsonElement quantity) => quantity.ValueKind switch
    {
        JsonValueKind.Undefined => 1,
        JsonValueKind.Number when quantity.TryGetDecimal(out var number)
            && number is >= 1 and <= int.MaxValue
            && decimal.IsInteger(number) => (int)number,
        _ => null,
    };

    /// <summary>An entry as the file has it. It takes a missing id and any quantity, so that a bad entry doesn't stop the other checks.</summary>
    private sealed record FileEntry(string? ProductId = null, JsonElement Quantity = default);
}

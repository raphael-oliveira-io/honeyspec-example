using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Prices;

/// <summary>Writes a price list as <c>prices.json</c>, the contract that <c>shopping</c> reads.</summary>
public static class PriceListFile
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        // The file is plain JSON, never embedded in HTML, so accents and quotes stay readable.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        // A price entry that isn't on promotion has no promotionalPrice field at all.
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Writes the file only when the price list is valid. Otherwise returns every problem found and leaves the path untouched.
    /// </summary>
    public static IReadOnlyList<string> Write(PriceList priceList, string path)
    {
        var problems = PriceListValidation.FindProblems(priceList);
        if (problems.Count > 0)
        {
            return problems;
        }

        // The contract is spelled out here, so renaming a C# property can't change it.
        var contract = new
        {
            currency = "EUR",
            supermarkets = priceList.Supermarkets.Select(supermarket => new
            {
                id = supermarket.Id,
                name = supermarket.Name,
            }),
            products = priceList.Products.Select(product => new
            {
                id = product.Id,
                name = product.Name,
                prices = product.Prices.Select(entry => new
                {
                    supermarketId = entry.SupermarketId,
                    regularPrice = entry.RegularPrice,
                    promotionalPrice = entry.PromotionalPrice,
                }),
            }),
        };

        File.WriteAllText(path, JsonSerializer.Serialize(contract, Options) + "\n");
        return [];
    }
}

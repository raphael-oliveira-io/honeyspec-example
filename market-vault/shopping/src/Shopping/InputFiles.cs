using System.Text.Json;

namespace Shopping;

/// <summary>What <c>prices.json</c> says. Fields the app doesn't know are ignored.</summary>
public sealed record PriceList(IReadOnlyList<Supermarket> Supermarkets, IReadOnlyList<Product> Products);

public sealed record Supermarket(string Id, string Name);

/// <summary>One exact item. A supermarket that doesn't sell it has no entry in <paramref name="Prices"/>.</summary>
public sealed record Product(string Id, string Name, IReadOnlyList<PriceEntry> Prices);

/// <summary>What a product costs at one supermarket, in euros. It has a promotional price only while on promotion.</summary>
public sealed record PriceEntry(string SupermarketId, decimal RegularPrice, decimal? PromotionalPrice = null)
{
    /// <summary>What one unit really costs: the promotional price if there is one, otherwise the regular price.</summary>
    public decimal UnitPrice => PromotionalPrice ?? RegularPrice;
}

public static class InputFile
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        // Without these, a missing price would silently be read as zero and a missing id as null.
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
    };

    /// <summary>Reads a file, or adds to <paramref name="problems"/> why it can't be read and returns null.</summary>
    public static T? Read<T>(string path, List<string> problems) where T : class
    {
        try
        {
            var content = JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options);
            if (content is null)
            {
                problems.Add($"{path} can't be read: it holds only null.");
            }

            return content;
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            problems.Add($"{path} doesn't exist.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            problems.Add($"{path} can't be read: {e.Message}");
        }

        return null;
    }
}

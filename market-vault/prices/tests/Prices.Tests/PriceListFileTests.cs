using System.Text;
using System.Text.Json;

namespace Prices.Tests;

public sealed class PriceListFileTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("prices-tests-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    // Ids and prices are typed in descending order, so sorting them the usual way would show.
    private static readonly PriceList SmallPriceList = new(
        Supermarkets:
        [
            new("zeta", "Zeta"),
            new("alfa", "Alfa Açaí"),
        ],
        Products:
        [
            new("tea-20", "Tea, 20 bags", [new("zeta", 2.50m), new("alfa", 0.99m)]),
            new("jam-300g", "Jam 300 g", [new("alfa", 3m)]),
        ]);

    [Fact]
    public void Writes_the_agreed_fields_in_the_order_they_are_typed()
    {
        const string expected = """
            {
              "currency": "EUR",
              "supermarkets": [
                { "id": "zeta", "name": "Zeta" },
                { "id": "alfa", "name": "Alfa Açaí" }
              ],
              "products": [
                {
                  "id": "tea-20",
                  "name": "Tea, 20 bags",
                  "prices": [
                    { "supermarketId": "zeta", "regularPrice": 2.50 },
                    { "supermarketId": "alfa", "regularPrice": 0.99 }
                  ]
                },
                {
                  "id": "jam-300g",
                  "name": "Jam 300 g",
                  "prices": [
                    { "supermarketId": "alfa", "regularPrice": 3 }
                  ]
                }
              ]
            }
            """;

        var written = File.ReadAllText(Write(SmallPriceList));

        Assert.Equal(WithoutLayout(expected), WithoutLayout(written));
    }

    [Fact]
    public void Writes_a_promotional_price_beside_the_regular_price_only_where_there_is_one()
    {
        var priceList = new PriceList(
            [new("zeta", "Zeta"), new("alfa", "Alfa")],
            [new("tea-20", "Tea, 20 bags", [new("zeta", 2.50m, 1.99m), new("alfa", 0.99m)])]);

        const string expected = """
            {
              "currency": "EUR",
              "supermarkets": [
                { "id": "zeta", "name": "Zeta" },
                { "id": "alfa", "name": "Alfa" }
              ],
              "products": [
                {
                  "id": "tea-20",
                  "name": "Tea, 20 bags",
                  "prices": [
                    { "supermarketId": "zeta", "regularPrice": 2.50, "promotionalPrice": 1.99 },
                    { "supermarketId": "alfa", "regularPrice": 0.99 }
                  ]
                }
              ]
            }
            """;

        var written = File.ReadAllText(Write(priceList));

        Assert.Equal(WithoutLayout(expected), WithoutLayout(written));
    }

    [Fact]
    public void Writes_UTF8_without_BOM_with_LF_line_endings_and_readable_names()
    {
        var bytes = File.ReadAllBytes(Write(SmallPriceList));

        Assert.Equal((byte)'{', bytes[0]);
        Assert.DoesNotContain((byte)'\r', bytes);
        Assert.Equal("}\n"u8.ToArray(), bytes[^2..]);
        Assert.Contains("Alfa Açaí", Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public void Writing_the_same_price_list_twice_gives_identical_files()
    {
        var first = File.ReadAllBytes(Write(SmallPriceList, "first.json"));
        var second = File.ReadAllBytes(Write(SmallPriceList, "second.json"));

        Assert.Equal(first, second);
    }

    [Fact]
    public void Writes_the_real_price_list_with_its_regular_prices_and_gaps()
    {
        // The data table of the spec: a product has no column for a supermarket that doesn't sell it.
        string[] expected =
        [
            "alba-semi-skimmed-milk-1l | Alba semi-skimmed milk 1 L | greenbasket 1.15 | corner-fresh 1.29 | maxisave 1.05",
            "graneiro-white-rice-1kg | Graneiro white rice 1 kg | greenbasket 1.89 | corner-fresh 2.15 | maxisave 1.69",
            "nonna-lia-spaghetti-500g | Nonna Lia spaghetti 500 g | greenbasket 1.19 | corner-fresh 1.35 | maxisave 0.99",
            "olivar-olive-oil-750ml | Olivar extra virgin olive oil 750 ml | greenbasket 8.29 | corner-fresh 9.79 | maxisave 8.49",
            "quinta-eggs-12 | Quinta free-range eggs, 12 | greenbasket 3.29 | corner-fresh 2.95 | maxisave 3.09",
            "torra-ground-coffee-250g | Torra ground coffee 250 g | greenbasket 4.49 | corner-fresh 4.99",
            "alba-butter-250g | Alba butter 250 g | greenbasket 2.79 | corner-fresh 2.99 | maxisave 2.59",
            "maren-tuna-olive-oil-120g | Maren tuna in olive oil 120 g | greenbasket 1.79 | maxisave 1.65",
            "horta-chopped-tomatoes-400g | Horta chopped tomatoes 400 g | greenbasket 0.79 | corner-fresh 1.09 | maxisave 0.85",
            "brisa-washing-up-liquid-500ml | Brisa washing-up liquid 500 ml | greenbasket 2.49 | corner-fresh 2.89",
        ];

        using var document = JsonDocument.Parse(File.ReadAllBytes(Write(CurrentPriceList.Value)));
        var root = document.RootElement;

        Assert.Equal(
            ["greenbasket | Greenbasket", "corner-fresh | Corner Fresh", "maxisave | Maxisave"],
            root.GetProperty("supermarkets").EnumerateArray().Select(supermarket =>
                $"{supermarket.GetProperty("id")} | {supermarket.GetProperty("name")}"));
        Assert.Equal(expected, root.GetProperty("products").EnumerateArray().Select(AsTableRow));
    }

    [Fact]
    public void Writes_the_real_price_list_with_its_promotional_prices()
    {
        // The promotional price table of the spec.
        string[] expected =
        [
            "alba-semi-skimmed-milk-1l | greenbasket | 1.15 | 0.99",
            "olivar-olive-oil-750ml | maxisave | 8.49 | 7.49",
            "torra-ground-coffee-250g | corner-fresh | 4.99 | 3.99",
            "alba-butter-250g | corner-fresh | 2.99 | 2.79",
        ];

        using var document = JsonDocument.Parse(File.ReadAllBytes(Write(CurrentPriceList.Value)));

        var onPromotion =
            from product in document.RootElement.GetProperty("products").EnumerateArray()
            from entry in product.GetProperty("prices").EnumerateArray()
            where entry.TryGetProperty("promotionalPrice", out _)
            select $"{product.GetProperty("id")} | {entry.GetProperty("supermarketId")} | {entry.GetProperty("regularPrice").GetRawText()} | {entry.GetProperty("promotionalPrice").GetRawText()}";

        Assert.Equal(expected, onPromotion);
    }

    [Fact]
    public void The_committed_file_matches_what_the_app_writes()
    {
        var committed = Path.Combine(RepoRoot(), "prices.json");

        Assert.True(File.Exists(committed), $"{committed} is missing. {HowToRegenerate}");
        Assert.True(
            File.ReadAllBytes(Write(CurrentPriceList.Value)).SequenceEqual(File.ReadAllBytes(committed)),
            $"{committed} is out of date. {HowToRegenerate}");
    }

    private const string HowToRegenerate = "Run `dotnet run --project src/Prices` from the repo root.";

    private static string AsTableRow(JsonElement product)
    {
        var prices = product.GetProperty("prices").EnumerateArray().Select(entry =>
            $"{entry.GetProperty("supermarketId")} {entry.GetProperty("regularPrice").GetRawText()}");

        return string.Join(" | ", [product.GetProperty("id").ToString(), product.GetProperty("name").ToString(), .. prices]);
    }

    private static string RepoRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "Prices.sln")))
        {
            folder = folder.Parent
                ?? throw new InvalidOperationException($"No Prices.sln above {AppContext.BaseDirectory}.");
        }

        return folder.FullName;
    }

    private string Write(PriceList priceList, string fileName = "prices.json")
    {
        var path = Path.Combine(_folder, fileName);
        Assert.Empty(PriceListFile.Write(priceList, path));
        return path;
    }

    // Keeps field names, field order and number literals; drops only the whitespace between tokens.
    private static string WithoutLayout(string json)
    {
        using var document = JsonDocument.Parse(json);
        return JsonSerializer.Serialize(document.RootElement);
    }
}

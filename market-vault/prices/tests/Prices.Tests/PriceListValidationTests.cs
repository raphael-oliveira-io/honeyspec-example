using System.Globalization;

namespace Prices.Tests;

public sealed class PriceListValidationTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("prices-tests-").FullName;

    private string OutputPath => Path.Combine(_folder, "prices.json");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private static readonly Supermarket Zeta = new("zeta", "Zeta");
    private static readonly Supermarket Alfa = new("alfa", "Alfa");
    private static readonly Product Tea = new("tea-20", "Tea, 20 bags", [new("zeta", 2.50m), new("alfa", 0.99m)]);

    [Fact]
    public void Reports_a_product_with_no_price_anywhere()
    {
        var priceList = new PriceList([Zeta, Alfa], [Tea, new("jam-300g", "Jam 300 g", [])]);

        AssertRejected(priceList, "Product \"jam-300g\" has no price at any supermarket.");
    }

    [Fact]
    public void Reports_a_repeated_supermarket_id()
    {
        var priceList = new PriceList([Zeta, Alfa, new("zeta", "Zeta Express")], [Tea]);

        AssertRejected(priceList, "Supermarket id \"zeta\" is used more than once: \"Zeta\", \"Zeta Express\".");
    }

    [Fact]
    public void Reports_a_repeated_product_id()
    {
        var priceList = new PriceList([Zeta, Alfa], [Tea, new("tea-20", "Green tea, 20 bags", [new("zeta", 3m)])]);

        AssertRejected(priceList, "Product id \"tea-20\" is used more than once: \"Tea, 20 bags\", \"Green tea, 20 bags\".");
    }

    [Fact]
    public void Reports_a_price_at_a_supermarket_that_is_not_listed()
    {
        var priceList = new PriceList([Zeta], [Tea]);

        AssertRejected(priceList, "Product \"tea-20\" has a price at supermarket \"alfa\", which is not listed.");
    }

    [Fact]
    public void Reports_more_than_one_price_entry_for_a_product_at_the_same_supermarket()
    {
        var priceList = new PriceList(
            [Zeta, Alfa],
            [new("tea-20", "Tea, 20 bags", [new("zeta", 2.50m), new("alfa", 0.99m), new("zeta", 2.50m)])]);

        AssertRejected(priceList, "Product \"tea-20\" has more than one price entry at supermarket \"zeta\".");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1.15")]
    public void Reports_a_regular_price_that_is_not_greater_than_zero(string regularPrice)
    {
        AssertRejected(
            WithRegularPrice(regularPrice),
            $"Product \"tea-20\" at supermarket \"zeta\": regular price {regularPrice} is not greater than zero.");
    }

    [Theory]
    [InlineData("1.155")]
    [InlineData("1.150")]
    public void Reports_a_regular_price_with_more_than_two_decimal_places(string regularPrice)
    {
        AssertRejected(
            WithRegularPrice(regularPrice),
            $"Product \"tea-20\" at supermarket \"zeta\": regular price {regularPrice} has more than two decimal places.");
    }

    // As text, because an attribute can't hold a decimal.
    private static PriceList WithRegularPrice(string regularPrice) => new(
        [Zeta],
        [new("tea-20", "Tea, 20 bags", [new("zeta", decimal.Parse(regularPrice, CultureInfo.InvariantCulture))])]);

    [Theory]
    [InlineData("2.50")]
    [InlineData("2.51")]
    public void Reports_a_promotional_price_that_is_not_lower_than_the_regular_price(string promotionalPrice)
    {
        AssertRejected(
            WithPromotionalPrice(promotionalPrice),
            $"Product \"tea-20\" at supermarket \"zeta\": promotional price {promotionalPrice} is not lower than the regular price 2.50.");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1.15")]
    public void Reports_a_promotional_price_that_is_not_greater_than_zero(string promotionalPrice)
    {
        AssertRejected(
            WithPromotionalPrice(promotionalPrice),
            $"Product \"tea-20\" at supermarket \"zeta\": promotional price {promotionalPrice} is not greater than zero.");
    }

    [Theory]
    [InlineData("1.155")]
    [InlineData("1.150")]
    public void Reports_a_promotional_price_with_more_than_two_decimal_places(string promotionalPrice)
    {
        AssertRejected(
            WithPromotionalPrice(promotionalPrice),
            $"Product \"tea-20\" at supermarket \"zeta\": promotional price {promotionalPrice} has more than two decimal places.");
    }

    private static PriceList WithPromotionalPrice(string promotionalPrice) => new(
        [Zeta],
        [new("tea-20", "Tea, 20 bags", [new("zeta", 2.50m, decimal.Parse(promotionalPrice, CultureInfo.InvariantCulture))])]);

    [Fact]
    public void Reports_all_problems_together()
    {
        var priceList = new PriceList(
            [Zeta, new("zeta", "Zeta Express")],
            [
                new("tea-20", "Tea, 20 bags", [new("zeta", -1.155m), new("alfa", 0.99m, 1.005m)]),
                new("jam-300g", "Jam 300 g", []),
            ]);

        AssertRejected(
            priceList,
            "Supermarket id \"zeta\" is used more than once: \"Zeta\", \"Zeta Express\".",
            "Product \"tea-20\" has a price at supermarket \"alfa\", which is not listed.",
            "Product \"tea-20\" at supermarket \"zeta\": regular price -1.155 is not greater than zero.",
            "Product \"tea-20\" at supermarket \"zeta\": regular price -1.155 has more than two decimal places.",
            "Product \"tea-20\" at supermarket \"alfa\": promotional price 1.005 has more than two decimal places.",
            "Product \"tea-20\" at supermarket \"alfa\": promotional price 1.005 is not lower than the regular price 0.99.",
            "Product \"jam-300g\" has no price at any supermarket.");
    }

    // Checks both promises about the file: none is created, and an existing one stays as it was.
    private void AssertRejected(PriceList priceList, params string[] expectedProblems)
    {
        AssertSameProblems(expectedProblems, PriceListFile.Write(priceList, OutputPath));
        Assert.False(File.Exists(OutputPath), "A file was created.");

        File.WriteAllText(OutputPath, "the last good file");
        AssertSameProblems(expectedProblems, PriceListFile.Write(priceList, OutputPath));
        Assert.Equal("the last good file", File.ReadAllText(OutputPath));
    }

    // The order in which problems are reported is not part of the promise.
    private static void AssertSameProblems(IEnumerable<string> expected, IEnumerable<string> actual) =>
        Assert.Equal(expected.Order(StringComparer.Ordinal), actual.Order(StringComparer.Ordinal));
}

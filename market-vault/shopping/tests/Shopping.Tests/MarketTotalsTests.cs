using System.Globalization;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Shopping.Tests;

public sealed class MarketTotalsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("shopping-tests-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    // Zeta sells everything, Alfa has no jam and Mid has only tea. Ids are not in alphabetical order, so sorting would show.
    private const string Prices = """
        {
          "currency": "EUR",
          "supermarkets": [
            { "id": "zeta", "name": "Zeta" },
            { "id": "alfa", "name": "Alfa" },
            { "id": "mid", "name": "Mid" }
          ],
          "products": [
            {
              "id": "tea-20",
              "name": "Tea, 20 bags",
              "prices": [
                { "supermarketId": "zeta", "regularPrice": 2.50 },
                { "supermarketId": "alfa", "regularPrice": 0.99 },
                { "supermarketId": "mid", "regularPrice": 1.10 }
              ]
            },
            {
              "id": "jam-300g",
              "name": "Jam 300 g",
              "prices": [{ "supermarketId": "zeta", "regularPrice": 3 }]
            },
            {
              "id": "bread",
              "name": "Bread",
              "prices": [
                { "supermarketId": "zeta", "regularPrice": 1.20 },
                { "supermarketId": "alfa", "regularPrice": 1.40 }
              ]
            }
          ]
        }
        """;

    // At regular prices Zeta is the cheapest and has the lowest price for tea. The promotion gives both to Alfa.
    private const string PromotionPrices = """
        {
          "supermarkets": [{ "id": "zeta", "name": "Zeta" }, { "id": "alfa", "name": "Alfa" }],
          "products": [
            { "id": "tea-20", "name": "Tea", "prices": [
              { "supermarketId": "zeta", "regularPrice": 2.00 },
              { "supermarketId": "alfa", "regularPrice": 2.50, "promotionalPrice": 1.80 }] },
            { "id": "bread", "name": "Bread", "prices": [
              { "supermarketId": "zeta", "regularPrice": 1.20 },
              { "supermarketId": "alfa", "regularPrice": 1.40 }] }
          ]
        }
        """;

    [Fact]
    public void A_card_shows_each_product_in_shopping_list_order_and_the_total()
    {
        var page = Page(Prices, """[{ "productId": "jam-300g" }, { "productId": "tea-20", "quantity": 3 }]""");

        var card = Card(page, "zeta");
        Assert.Contains("Zeta", Text(card));
        // The unit price is shown only when the quantity is above 1.
        Assert.Equal(["Jam 300 g Lowest price 1 €3.00", "Tea, 20 bags 3 × €2.50 €7.50"], Rows(card));
        Assert.EndsWith("Total €10.50", Text(card));
    }

    [Theory]
    [InlineData("alfa", "Total Incomplete: 1 product missing €2.39")]
    [InlineData("mid", "Total Incomplete: 2 products missing €1.10")]
    public void An_incomplete_total_covers_only_the_products_sold_and_says_how_many_are_missing(string supermarketId, string total)
    {
        var page = Page(Prices, """[{ "productId": "tea-20" }, { "productId": "jam-300g" }, { "productId": "bread" }]""");

        var card = Card(page, supermarketId);
        Assert.True(card.HasAttribute("data-incomplete"));
        Assert.EndsWith(total, Text(card));
        Assert.False(Card(page, "zeta").HasAttribute("data-incomplete"));
        Assert.DoesNotContain("Incomplete", Text(Card(page, "zeta")));
    }

    [Fact]
    public void A_missing_product_keeps_its_row_without_a_price()
    {
        var page = Page(Prices, """[{ "productId": "tea-20" }, { "productId": "jam-300g", "quantity": 2 }, { "productId": "bread" }]""");

        var card = Card(page, "alfa");
        Assert.Equal(["Tea, 20 bags Lowest price 1 €0.99", "Jam 300 g 2 not sold here", "Bread 1 €1.40"], Rows(card));
        Assert.Equal("jam-300g", Assert.Single(card.QuerySelectorAll("[data-missing]")).GetAttribute("data-product"));
        Assert.Empty(Card(page, "zeta").QuerySelectorAll("[data-missing]"));
    }

    [Fact]
    public void Only_a_complete_supermarket_is_the_cheapest_even_when_an_incomplete_one_has_a_lower_total()
    {
        var page = Page(Prices, """[{ "productId": "tea-20" }, { "productId": "jam-300g" }]""");

        Assert.Equal(["zeta"], Cheapest(page));
        Assert.Contains("Cheapest supermarket", Text(Card(page, "zeta")));
        Assert.DoesNotContain("Cheapest supermarket", Text(Card(page, "alfa")));
    }

    [Fact]
    public void All_supermarkets_that_tie_are_the_cheapest()
    {
        var page = Page(
            OneProductPrices(("dear", "2.01"), ("first", "2.00"), ("second", "2")),
            """[{ "productId": "tea-20" }]""");

        Assert.Equal(["first", "second"], Cheapest(page));
    }

    [Fact]
    public void Without_a_complete_supermarket_nothing_is_highlighted_and_the_page_says_so_above_the_cards()
    {
        var prices = Prices.Replace("""{ "supermarketId": "zeta", "regularPrice": 1.20 },""", "");

        var page = Page(prices, """[{ "productId": "jam-300g" }, { "productId": "bread" }]""");

        Assert.Empty(Cheapest(page));
        Assert.Equal(3, Cards(page).Length);
        var text = Text(page.Body!);
        var message = text.IndexOf("No supermarket sells everything on your list", StringComparison.Ordinal);
        Assert.InRange(message, 0, text.IndexOf(Text(page.QuerySelector("[data-supermarket]")!), StringComparison.Ordinal));
    }

    [Fact]
    public void With_a_complete_supermarket_the_page_does_not_say_that_none_sells_everything()
    {
        var page = Page(Prices, """[{ "productId": "tea-20" }]""");

        Assert.DoesNotContain("No supermarket sells everything", Text(page.Body!));
    }

    [Fact]
    public void Complete_supermarkets_come_first_by_total_then_incomplete_ones_by_missing_products_and_total()
    {
        const string prices = """
            {
              "supermarkets": [
                { "id": "two-missing", "name": "A" },
                { "id": "one-missing-dear", "name": "B" },
                { "id": "one-missing-cheap", "name": "C" },
                { "id": "one-missing-cheap-too", "name": "D" },
                { "id": "complete-dear", "name": "E" },
                { "id": "complete-dear-too", "name": "F" },
                { "id": "complete-cheap", "name": "G" }
              ],
              "products": [
                { "id": "a", "name": "A", "prices": [
                  { "supermarketId": "two-missing", "regularPrice": 0.10 },
                  { "supermarketId": "one-missing-dear", "regularPrice": 1 },
                  { "supermarketId": "one-missing-cheap", "regularPrice": 1 },
                  { "supermarketId": "one-missing-cheap-too", "regularPrice": 1 },
                  { "supermarketId": "complete-dear", "regularPrice": 5 },
                  { "supermarketId": "complete-dear-too", "regularPrice": 5 },
                  { "supermarketId": "complete-cheap", "regularPrice": 4 }] },
                { "id": "b", "name": "B", "prices": [
                  { "supermarketId": "one-missing-dear", "regularPrice": 2 },
                  { "supermarketId": "one-missing-cheap", "regularPrice": 1 },
                  { "supermarketId": "one-missing-cheap-too", "regularPrice": 1 },
                  { "supermarketId": "complete-dear", "regularPrice": 5 },
                  { "supermarketId": "complete-dear-too", "regularPrice": 5 },
                  { "supermarketId": "complete-cheap", "regularPrice": 5 }] },
                { "id": "c", "name": "C", "prices": [
                  { "supermarketId": "complete-dear", "regularPrice": 5 },
                  { "supermarketId": "complete-dear-too", "regularPrice": 5 },
                  { "supermarketId": "complete-cheap", "regularPrice": 5 }] }
              ]
            }
            """;

        var page = Page(prices, """[{ "productId": "a" }, { "productId": "b" }, { "productId": "c" }]""");

        Assert.Equal(
            [
                "complete-cheap", "complete-dear", "complete-dear-too",
                "one-missing-cheap", "one-missing-cheap-too", "one-missing-dear", "two-missing",
            ],
            Cards(page));
    }

    [Fact]
    public void Names_and_ids_are_escaped()
    {
        const string prices = """
            {
              "supermarkets": [{ "id": "a\"b", "name": "<b>Fish</b> & Co" }],
              "products": [{ "id": "x\"y", "name": "Tea <script>alert(1)</script>", "prices": [{ "supermarketId": "a\"b", "regularPrice": 1 }] }]
            }
            """;

        var page = Page(prices, """[{ "productId": "x\"y" }]""");

        var card = Assert.Single(page.QuerySelectorAll("[data-supermarket]"));
        Assert.Equal("a\"b", card.GetAttribute("data-supermarket"));
        Assert.Contains("<b>Fish</b> & Co", Text(card));
        Assert.Equal(["Tea <script>alert(1)</script> Lowest price 1 €1.00"], Rows(card));
        Assert.Equal("x\"y", Assert.Single(card.QuerySelectorAll("[data-product]")).GetAttribute("data-product"));
    }

    [Fact]
    public void Prices_are_written_the_same_under_another_regional_setting()
    {
        var before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");
        try
        {
            var page = Page(OneProductPrices(("zeta", "1234.5")), """[{ "productId": "tea-20", "quantity": 2 }]""");

            Assert.Equal(["Tea Lowest price 2 × €1234.50 €2469.00"], Rows(Card(page, "zeta")));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void Fields_the_app_does_not_know_are_ignored()
    {
        const string prices = """
            {
              "version": 2,
              "supermarkets": [{ "id": "zeta", "name": "Zeta", "city": "Porto" }],
              "products": [{ "id": "tea-20", "name": "Tea", "prices": [
                { "supermarketId": "zeta", "regularPrice": 2.50, "loyaltyPrice": 1.99 }] }]
            }
            """;

        var page = Page(prices, """[{ "productId": "tea-20" }]""");

        Assert.EndsWith("Total €2.50", Text(Card(page, "zeta")));
    }

    [Fact]
    public void The_page_is_one_file_with_its_CSS_inside_and_no_JavaScript()
    {
        var page = Page(Prices, """[{ "productId": "tea-20" }]""");

        Assert.NotEmpty(page.QuerySelectorAll("style"));
        Assert.Empty(page.QuerySelectorAll("script, link, img, iframe, [src], [href]"));
        Assert.DoesNotContain("url(", page.Source.Text);
        Assert.DoesNotContain("@import", page.Source.Text);
    }

    [Fact]
    public void The_lowest_price_of_each_product_is_marked_even_at_an_incomplete_supermarket()
    {
        var page = Page(Prices, """[{ "productId": "tea-20", "quantity": 2 }, { "productId": "jam-300g" }, { "productId": "bread" }]""");

        Assert.Equal(["jam-300g", "bread"], LowestPrices(page, "zeta"));
        Assert.Equal(["tea-20"], LowestPrices(page, "alfa"));
        Assert.Empty(LowestPrices(page, "mid"));
        Assert.Equal(
            ["Tea, 20 bags Lowest price 2 × €0.99 €1.98", "Jam 300 g 1 not sold here", "Bread 1 €1.40"],
            Rows(Card(page, "alfa")));
    }

    [Fact]
    public void All_prices_that_tie_for_the_lowest_are_marked()
    {
        var page = Page(
            OneProductPrices(("dear", "2.01"), ("first", "2.00"), ("second", "2")),
            """[{ "productId": "tea-20" }]""");

        Assert.Equal(["tea-20"], LowestPrices(page, "first"));
        Assert.Equal(["tea-20"], LowestPrices(page, "second"));
        Assert.Empty(LowestPrices(page, "dear"));
    }

    [Fact]
    public void A_promotional_price_counts_in_the_total_instead_of_the_regular_price()
    {
        var page = Page(PromotionPrices, """[{ "productId": "tea-20", "quantity": 2 }, { "productId": "bread" }]""");

        Assert.EndsWith("Total €5.20", Text(Card(page, "zeta")));
        Assert.EndsWith("Total €5.00", Text(Card(page, "alfa")));
    }

    [Theory]
    [InlineData(1, "Tea Lowest price 1 × Regular price €2.50 Promotional price €1.80 €1.80")]
    [InlineData(2, "Tea Lowest price 2 × Regular price €2.50 Promotional price €1.80 €3.60")]
    public void A_row_on_promotion_shows_the_regular_price_crossed_out_beside_the_promotional_price(int quantity, string row)
    {
        var page = Page(PromotionPrices, $$"""[{ "productId": "tea-20", "quantity": {{quantity}} }, { "productId": "bread" }]""");

        var card = Card(page, "alfa");
        Assert.Equal([row, "Bread 1 €1.40"], Rows(card));
        var regularPrice = Assert.Single(card.QuerySelectorAll("[data-regular-price]"));
        Assert.Equal("€2.50", Text(regularPrice));
        Assert.Equal("s", regularPrice.LocalName);
        Assert.Empty(Card(page, "zeta").QuerySelectorAll("[data-regular-price]"));
    }

    [Fact]
    public void A_promotional_price_can_change_the_cheapest_supermarket_the_card_order_and_the_lowest_price()
    {
        const string shoppingList = """[{ "productId": "tea-20", "quantity": 2 }, { "productId": "bread" }]""";

        var before = Page(PromotionPrices.Replace(""", "promotionalPrice": 1.80""", ""), shoppingList);
        Assert.Equal(["zeta"], Cheapest(before));
        Assert.Equal(["zeta", "alfa"], Cards(before));
        Assert.Equal(["tea-20", "bread"], LowestPrices(before, "zeta"));
        Assert.Empty(LowestPrices(before, "alfa"));

        var after = Page(PromotionPrices, shoppingList);
        Assert.Equal(["alfa"], Cheapest(after));
        Assert.Equal(["alfa", "zeta"], Cards(after));
        Assert.Equal(["bread"], LowestPrices(after, "zeta"));
        Assert.Equal(["tea-20"], LowestPrices(after, "alfa"));
    }

    [Fact]
    public void A_promotion_never_makes_an_incomplete_supermarket_the_cheapest()
    {
        var prices = Prices.Replace("\"regularPrice\": 0.99", "\"regularPrice\": 0.99, \"promotionalPrice\": 0.10");

        var page = Page(prices, """[{ "productId": "tea-20" }, { "productId": "jam-300g" }]""");

        Assert.EndsWith("Total Incomplete: 1 product missing €0.10", Text(Card(page, "alfa")));
        Assert.Equal(["zeta"], Cheapest(page));
        Assert.Equal("zeta", Cards(page)[0]);
    }

    [Theory]
    [InlineData("prices.json")]
    [InlineData("shopping-list.json")]
    public void A_missing_file_is_a_problem(string fileName)
    {
        WriteInputs(Prices, """[{ "productId": "tea-20" }]""");
        File.Delete(PathTo(fileName));

        Assert.Contains(PathTo(fileName), Assert.Single(Run()));
    }

    [Theory]
    [InlineData("prices.json", "{ not json")]
    [InlineData("prices.json", "")]
    [InlineData("prices.json", "null")]
    [InlineData("prices.json", """{ "products": [] }""")]
    [InlineData("shopping-list.json", "[{ not json")]
    [InlineData("shopping-list.json", "null")]
    [InlineData("shopping-list.json", """{ "productId": "tea-20" }""")]
    [InlineData("shopping-list.json", """[{ "quantity": 2 }]""")]
    [InlineData("shopping-list.json", "[null]")]
    public void An_unreadable_file_is_a_problem(string fileName, string content)
    {
        WriteInputs(Prices, """[{ "productId": "tea-20" }]""");
        File.WriteAllText(PathTo(fileName), content);

        Assert.Contains(PathTo(fileName), Assert.Single(Run()));
    }

    [Fact]
    public void An_empty_shopping_list_is_a_problem()
    {
        WriteInputs(Prices, "[]");

        var problem = Assert.Single(Run());
        Assert.Contains(PathTo("shopping-list.json"), problem);
        Assert.Contains("empty", problem);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("99999999999")]
    [InlineData("\"2\"")]
    [InlineData("null")]
    public void A_quantity_that_is_not_a_whole_number_of_1_or_more_is_a_problem(string quantity)
    {
        WriteInputs(Prices, $$"""[{ "productId": "tea-20", "quantity": {{quantity}} }]""");

        var problem = Assert.Single(Run());
        Assert.Contains("tea-20", problem);
        Assert.Contains(quantity, problem);
    }

    [Fact]
    public void A_whole_quantity_may_be_written_with_a_decimal_point()
    {
        var page = Page(Prices, """[{ "productId": "tea-20", "quantity": 2.0 }]""");

        Assert.EndsWith("Total €5.00", Text(Card(page, "zeta")));
    }

    [Fact]
    public void An_entry_without_a_product_does_not_hide_the_other_problems()
    {
        WriteInputs(Prices, """[null, { "quantity": 2 }, { "productId": "bread", "quantity": 0 }]""");

        Assert.Collection(
            Run(),
            problem => Assert.Contains("entry 1", problem),
            problem => Assert.Contains("entry 2", problem),
            problem => Assert.Contains("bread", problem));
    }

    [Fact]
    public void A_product_listed_more_than_once_is_one_problem()
    {
        WriteInputs(Prices, """[{ "productId": "tea-20" }, { "productId": "bread" }, { "productId": "tea-20", "quantity": 2 }, { "productId": "tea-20" }]""");

        var problem = Assert.Single(Run());
        Assert.Contains("tea-20", problem);
        Assert.Contains("more than once", problem);
    }

    [Fact]
    public void An_unknown_product_is_a_problem()
    {
        WriteInputs(Prices, """[{ "productId": "tea-20" }, { "productId": "tee-20" }]""");

        var problem = Assert.Single(Run());
        Assert.Contains("tee-20", problem);
        Assert.Contains("unknown", problem);
    }

    [Fact]
    public void Every_problem_in_the_shopping_list_is_reported_together()
    {
        WriteInputs(Prices, """
            [
              { "productId": "tee-20", "quantity": 0 },
              { "productId": "bread", "quantity": 1.5 },
              { "productId": "jam-300g" },
              { "productId": "jam-300g" }
            ]
            """);

        Assert.Collection(
            Run().Order(StringComparer.Ordinal),
            problem => Assert.Contains("bread", problem),
            problem => Assert.Contains("jam-300g", problem),
            problem => Assert.Contains("tee-20", problem),
            problem => Assert.Contains("tee-20", problem));
    }

    [Fact]
    public void The_shopping_list_is_still_checked_when_the_price_list_cannot_be_read()
    {
        WriteInputs("{ not json", """[{ "productId": "tea-20", "quantity": 0 }, { "productId": "bread" }, { "productId": "bread" }]""");

        var problems = Run();

        Assert.Equal(3, problems.Count);
        Assert.Contains(problems, problem => problem.Contains(PathTo("prices.json")));
        Assert.Contains(problems, problem => problem.Contains("tea-20"));
        Assert.Contains(problems, problem => problem.Contains("bread"));
    }

    [Fact]
    public void A_problem_leaves_an_existing_page_unchanged()
    {
        File.WriteAllText(PathTo("market-totals.html"), "the last good page");
        WriteInputs(Prices, """[{ "productId": "tee-20" }]""");

        Assert.NotEmpty(Run());

        Assert.Equal("the last good page", File.ReadAllText(PathTo("market-totals.html")));
    }

    [Fact]
    public void A_problem_creates_no_page_when_there_was_none()
    {
        WriteInputs(Prices, """[{ "productId": "tea-20", "quantity": 0 }]""");

        Assert.NotEmpty(Run());

        Assert.False(File.Exists(PathTo("market-totals.html")));
    }

    private static string OneProductPrices(params (string SupermarketId, string RegularPrice)[] prices) => $$"""
        {
          "supermarkets": [{{string.Join(", ", prices.Select(price => $$"""{ "id": "{{price.SupermarketId}}", "name": "{{price.SupermarketId}}" }"""))}}],
          "products": [{ "id": "tea-20", "name": "Tea", "prices": [{{string.Join(", ", prices.Select(price => $$"""{ "supermarketId": "{{price.SupermarketId}}", "regularPrice": {{price.RegularPrice}} }"""))}}] }]
        }
        """;

    private static string[] Cards(IDocument page) => SupermarketIds(page, "[data-supermarket]");

    private static string[] Cheapest(IDocument page) => SupermarketIds(page, "[data-supermarket][data-cheapest]");

    private static string[] SupermarketIds(IDocument page, string selector) =>
        [.. page.QuerySelectorAll(selector).Select(card => card.GetAttribute("data-supermarket")!)];

    private IDocument Page(string prices, string shoppingList)
    {
        WriteInputs(prices, shoppingList);

        Assert.Empty(Run());

        return new HtmlParser().ParseDocument(File.ReadAllText(PathTo("market-totals.html")));
    }

    private void WriteInputs(string prices, string shoppingList)
    {
        File.WriteAllText(PathTo("prices.json"), prices);
        File.WriteAllText(PathTo("shopping-list.json"), shoppingList);
    }

    /// <summary>Runs the operation on the files in the test folder and returns the problems it reports.</summary>
    private IReadOnlyList<string> Run() =>
        MarketTotals.Write(PathTo("prices.json"), PathTo("shopping-list.json"), PathTo("market-totals.html"));

    private string PathTo(string fileName) => Path.Combine(_folder, fileName);

    private static IElement Card(IDocument page, string supermarketId) =>
        Assert.Single(page.QuerySelectorAll($"[data-supermarket='{supermarketId}']"));

    private static string[] LowestPrices(IDocument page, string supermarketId) =>
        [.. Card(page, supermarketId).QuerySelectorAll("[data-product][data-lowest-price]").Select(row => row.GetAttribute("data-product")!)];

    private static string[] Rows(IElement card) => [.. card.QuerySelectorAll("[data-product]").Select(Text)];

    // What a reader sees, with every run of whitespace collapsed to one space.
    private static string Text(INode node) =>
        string.Join(' ', node.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}

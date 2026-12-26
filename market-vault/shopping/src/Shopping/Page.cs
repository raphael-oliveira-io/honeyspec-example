using System.Globalization;
using System.Net;
using System.Text;

namespace Shopping;

/// <summary>Turns a comparison into a single HTML file that needs nothing else.</summary>
/// <remarks>The <c>data-</c> attributes are for tests and tools; the classes are only for the CSS.</remarks>
public static class Page
{
    private const string Css = """
        :root { color-scheme: light; font-family: system-ui, sans-serif; color: #1f2933; background: #f4f5f7; }
        body { margin: 0; padding: 2rem 1rem; }
        main { max-width: 72rem; margin: 0 auto; }
        h1 { margin: 0 0 1.5rem; font-size: 1.75rem; }
        .notice { margin: 0 0 1.5rem; padding: .75rem 1rem; border-left: 4px solid #b45309; background: #fff7ed; }
        .cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 20rem), 1fr)); gap: 1rem; align-items: start; }
        .card { padding: 1.25rem; border: 2px solid #d5d9df; border-radius: .5rem; background: #fff; }
        .card.cheapest { border-color: #15803d; background: #f0fdf4; }
        .card h2 { margin: 0; font-size: 1.25rem; }
        .badge { display: inline-block; margin: .5rem 0 0; padding: .2rem .6rem; border-radius: 1rem; background: #15803d; color: #fff; font-size: .875rem; font-weight: 600; }
        table { width: 100%; margin-top: 1rem; border-collapse: collapse; }
        th, td { padding: .4rem 0; text-align: left; vertical-align: baseline; }
        td + td { padding-left: .75rem; }
        td:last-child { text-align: right; white-space: nowrap; }
        .quantity { white-space: nowrap; }
        .lowest-price { display: block; color: #4b5563; font-size: .75rem; }
        .promotion { display: inline-block; vertical-align: top; font-size: .75rem; line-height: 1.5; }
        .promotion span { display: block; }
        .regular-price { color: #4b5563; }
        .missing { color: #6b7280; }
        tfoot th, tfoot td { padding-top: .75rem; border-top: 1px solid #d5d9df; font-size: 1.125rem; font-weight: 700; }
        .incomplete { display: block; color: #b45309; font-size: .875rem; }
        """;

    public static string Render(Comparison comparison)
    {
        var html = new StringBuilder();
        html.Append($"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Market totals</title>
            <style>
            {Css}
            </style>
            </head>
            <body>
            <main>
            <h1>Market totals</h1>

            """);
        if (!comparison.HasCompleteSupermarket)
        {
            html.Append("""
                <p class="notice">No supermarket sells everything on your list</p>

                """);
        }

        html.Append("""
            <div class="cards">

            """);
        foreach (var result in comparison.Results)
        {
            AppendCard(html, result, comparison);
        }

        html.Append("""
            </div>
            </main>
            </body>
            </html>

            """);
        return html.ToString();
    }

    private static void AppendCard(StringBuilder html, SupermarketResult result, Comparison comparison)
    {
        var isCheapest = comparison.IsCheapest(result);
        var cssClass = isCheapest ? "card cheapest" : "card";
        var cheapest = isCheapest ? " data-cheapest" : "";
        var incomplete = result.IsComplete ? "" : " data-incomplete";
        // Stated in text too, so that it doesn't depend on seeing the colour.
        var badge = isCheapest ? """<p class="badge">Cheapest supermarket</p>""" : "";
        html.Append($"""
            <section class="{cssClass}" data-supermarket="{Escape(result.Supermarket.Id)}"{cheapest}{incomplete}>
            <h2>{Escape(result.Supermarket.Name)}</h2>
            {badge}
            <table>
            <tbody>

            """);
        foreach (var line in result.Lines)
        {
            AppendRow(html, line, comparison.IsLowestPrice(line));
        }

        var label = result.IsComplete ? "" : $""" <span class="incomplete">{IncompleteLabel(result.MissingProducts)}</span>""";
        html.Append($"""
            </tbody>
            <tfoot>
            <tr><th colspan="2" scope="row">Total{label}</th> <td>{Euros(result.Total)}</td></tr>
            </tfoot>
            </table>
            </section>

            """);
    }

    private static void AppendRow(StringBuilder html, Line line, bool isLowestPrice)
    {
        var missing = line.IsMissing ? """ class="missing" data-missing""" : "";
        var lowestPrice = isLowestPrice ? " data-lowest-price" : "";
        var mark = isLowestPrice ? """ <span class="lowest-price">Lowest price</span>""" : "";
        var quantity = line switch
        {
            // Both prices are named in text too, so that they don't depend on seeing the crossing out.
            { PriceEntry: { PromotionalPrice: { } promotionalPrice, RegularPrice: var regularPrice } } =>
                $"""{line.Quantity} × <span class="promotion"><span class="regular-price">Regular price <s data-regular-price>{Euros(regularPrice)}</s></span> <span>Promotional price {Euros(promotionalPrice)}</span></span>""",
            { Quantity: > 1, UnitPrice: { } unitPrice } => $"{line.Quantity} × {Euros(unitPrice)}",
            _ => $"{line.Quantity}",
        };
        var lineTotalText = line.LineTotal is { } lineTotal ? Euros(lineTotal) : "not sold here";
        html.Append($"""
            <tr data-product="{Escape(line.Product.Id)}"{missing}{lowestPrice}><td>{Escape(line.Product.Name)}{mark}</td> <td class="quantity">{quantity}</td> <td>{lineTotalText}</td></tr>

            """);
    }

    private static string IncompleteLabel(int missingProducts) =>
        $"Incomplete: {missingProducts} {(missingProducts == 1 ? "product" : "products")} missing";

    private static string Euros(decimal amount) => "€" + amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Escape(string text) => WebUtility.HtmlEncode(text);
}

using Shopping;

var pricesPath = "../prices/prices.json";
var shoppingListPath = "shopping-list.json";

for (var i = 0; i < args.Length; i += 2)
{
    var value = i + 1 < args.Length ? args[i + 1] : null;
    switch (args[i])
    {
        case "--prices" when !string.IsNullOrEmpty(value):
            pricesPath = value;
            break;
        case "--list" when !string.IsNullOrEmpty(value):
            shoppingListPath = value;
            break;
        default:
            Console.Error.WriteLine("Usage: dotnet run --project src/Shopping [-- [--prices <path>] [--list <path>]]");
            return 1;
    }
}

var outputPath = Path.GetFullPath("market-totals.html");
var problems = MarketTotals.Write(pricesPath, shoppingListPath, outputPath);
if (problems.Count > 0)
{
    foreach (var problem in problems)
    {
        Console.Error.WriteLine(problem);
    }

    Console.Error.WriteLine($"{outputPath} was not written.");
    return 1;
}

Console.WriteLine($"Wrote {outputPath}");
return 0;

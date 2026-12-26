using Prices;

var path = Path.GetFullPath("prices.json");
var problems = PriceListFile.Write(CurrentPriceList.Value, path);

if (problems.Count > 0)
{
    Console.Error.WriteLine($"The price list has problems, so {path} was not written:");
    foreach (var problem in problems)
    {
        Console.Error.WriteLine($"- {problem}");
    }

    return 1;
}

Console.WriteLine($"Wrote {path}");
return 0;

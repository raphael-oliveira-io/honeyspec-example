namespace Prices;

/// <summary>The price list the app writes. Supermarkets, brands and prices are invented.</summary>
public static class CurrentPriceList
{
    // Ids are permanent: a name may change, but an id is never changed or reused.
    private const string Greenbasket = "greenbasket";
    private const string CornerFresh = "corner-fresh";
    private const string Maxisave = "maxisave";

    public static PriceList Value { get; } = new(
        Supermarkets:
        [
            new(Greenbasket, "Greenbasket"),
            new(CornerFresh, "Corner Fresh"),
            new(Maxisave, "Maxisave"),
        ],
        Products:
        [
            new("alba-semi-skimmed-milk-1l", "Alba semi-skimmed milk 1 L",
                [new(Greenbasket, 1.15m, 0.99m), new(CornerFresh, 1.29m), new(Maxisave, 1.05m)]),
            new("graneiro-white-rice-1kg", "Graneiro white rice 1 kg",
                [new(Greenbasket, 1.89m), new(CornerFresh, 2.15m), new(Maxisave, 1.69m)]),
            new("nonna-lia-spaghetti-500g", "Nonna Lia spaghetti 500 g",
                [new(Greenbasket, 1.19m), new(CornerFresh, 1.35m), new(Maxisave, 0.99m)]),
            new("olivar-olive-oil-750ml", "Olivar extra virgin olive oil 750 ml",
                [new(Greenbasket, 8.29m), new(CornerFresh, 9.79m), new(Maxisave, 8.49m, 7.49m)]),
            new("quinta-eggs-12", "Quinta free-range eggs, 12",
                [new(Greenbasket, 3.29m), new(CornerFresh, 2.95m), new(Maxisave, 3.09m)]),
            new("torra-ground-coffee-250g", "Torra ground coffee 250 g",
                [new(Greenbasket, 4.49m), new(CornerFresh, 4.99m, 3.99m)]),
            new("alba-butter-250g", "Alba butter 250 g",
                [new(Greenbasket, 2.79m), new(CornerFresh, 2.99m, 2.79m), new(Maxisave, 2.59m)]),
            new("maren-tuna-olive-oil-120g", "Maren tuna in olive oil 120 g",
                [new(Greenbasket, 1.79m), new(Maxisave, 1.65m)]),
            new("horta-chopped-tomatoes-400g", "Horta chopped tomatoes 400 g",
                [new(Greenbasket, 0.79m), new(CornerFresh, 1.09m), new(Maxisave, 0.85m)]),
            new("brisa-washing-up-liquid-500ml", "Brisa washing-up liquid 500 ml",
                [new(Greenbasket, 2.49m), new(CornerFresh, 2.89m)]),
        ]);
}

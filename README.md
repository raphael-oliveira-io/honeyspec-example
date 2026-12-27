# Honeyspec example

A finished example of a vault made with [Honeyspec](https://github.com/raphael-oliveira-io/honeyspec), a Claude Code plugin that links the specs, tickets and decisions of one or more repos in a single Obsidian vault. The notes follow the workflow of [Matt Pocock's skills](https://github.com/mattpocock/skills).

The system is called Market and has two small .NET projects:

- **`prices`** holds a list of invented supermarket prices and writes it to `prices.json`.
- **`shopping`** reads that file and a shopping list, and writes a page that shows which supermarket is cheapest for the list.

Each project has one feature taken from brief to spec to three tickets, all implemented.

## Open it in Obsidian

1. Clone this repo or download it as a ZIP.
2. In Obsidian, choose **Open folder as vault** and pick the **`market-vault`** folder inside it, not the folder with this README.
3. Start at `_Hub/Market.md`, then open the graph view.

You don't need the plugin or Claude Code to look around. The graph colors were set by hand for this example, and the file explorer hides the code folders with a CSS snippet (**Settings → Appearance → CSS snippets**).

## What to look at

| Note | What it shows |
|---|---|
| `_Hub/Market.md` | The entry note, which links to both projects |
| `prices/docs/specs/price-list/price-list - brief.md` | An idea, with the answers from the grilling |
| `prices/docs/specs/price-list/price-list - spec.md` | The spec, with its ticket checklist |
| `shopping/docs/specs/market-totals/issues/market-totals-03-promotional-price.md` | A ticket that was blocked by a ticket in the other project |
| `_Hub/adr/system-0001-prices-json-is-the-contract.md` | A decision that both projects share |

## Run the code

You need the .NET 11 SDK. `prices.json` is already here, so this is enough to write `market-totals.html`, which you can open in a browser:

```
cd market-vault/shopping
dotnet run --project src/Shopping
```

To write `prices.json` again, run `dotnet run --project src/Prices` in `market-vault/prices`. `dotnet test` works in both folders.

## One difference from a real vault

In a real vault, `prices` and `shopping` are separate git repos, each with its own history. Here they are plain folders in one repo, so that a single clone gets everything. That is why the notes call them repos.

To start your own vault, follow [the plugin's README](https://github.com/raphael-oliveira-io/honeyspec#set-up-a-vault) instead of copying this one.

## License

MIT. See [LICENSE](LICENSE). The files in `docs/agents/` come from the setup in [Matt Pocock's skills](https://github.com/mattpocock/skills), also MIT.

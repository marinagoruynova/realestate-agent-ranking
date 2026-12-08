# Real Estate Agent Ranking

A .NET 10 command-line tool that ranks real estate agents (*makelaars*) by how many properties they have for sale on Funda.

Typical questions it answers:

- Which agents in Amsterdam have the most properties for sale?
- Which agents in Amsterdam have the most properties *with a garden* for sale?

## How it works

1. **`load`** fetches all matching listings from the Funda API and shows progress as it goes. When the last page has been read, the listings are kept in memory as a snapshot for that city and feature. If any page fails to load, the whole load fails and you need to run `load` again (see [decisions.md](decisions.md) for details).
2. **`top`** ranks the agents in a loaded snapshot by number of listings, highest first. Ties are ordered by agent ID.


## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A Funda API base URL and API key

## Configuration

The tool needs two settings, `Funda:BaseUrl` and `Funda:ApiKey`. It reads them from these sources, and a later source overrides an earlier one:

1. `RealEstateAgentRanking.CLI/appsettings.json` (committed, contains placeholders only)
2. `appsettings.local.json` next to the executable (optional)
3. Environment variables `Funda__BaseUrl` and `Funda__ApiKey`

Do not put a real API key in `appsettings.json`. Use environment variables or an `appsettings.local.json` that is not committed:

```json
{
  "Funda": {
    "BaseUrl": "https://<funda-api-host>/",
    "ApiKey": "<your-api-key>"
  }
}
```

With environment variables in PowerShell:

```powershell
$env:Funda__BaseUrl = "https://<funda-api-host>/"
$env:Funda__ApiKey  = "<your-api-key>"
```

or in bash:

```bash
export Funda__BaseUrl="https://<funda-api-host>/"
export Funda__ApiKey="<your-api-key>"
```

If either setting is missing, the tool prints an error and exits.

## Usage

Build and start the interactive shell:

```bash
dotnet run --project RealEstateAgentRanking.CLI
```

### Commands

| Command | Description |
|---|---|
| `load -c <city> -f <feature>` | Load all for-sale listings in `<city>` with `<feature>` from Funda. |
| `top -c <city> -f <feature> -n <number>` | Show the `<number>` agents with the most listings. Run `load` for the same city and feature first. |
| `help` | List the commands and supported features. |
| `exit` | Quit (Ctrl+Z / Ctrl+D also works). |

Supported features:

- `none`: all listings in the city
- `garden`: only listings with a garden (`tuin`)

City names are not case-sensitive. Arguments must be given in the order shown above.

### Example session

```text
Welcome to the Real Estate Agent Ranking CLI!
Type 'help' for a list of commands.
> load -c amsterdam -f none
Start loading data for -c amsterdam -f none
Loading amsterdam... 3512 listing(s)
Loading is done. 3512 listing(s) loaded for amsterdam.
> top -c amsterdam -f none -n 10
1. Agent A: 182 listing(s)
2. Agent B: 140 listing(s)
...
> load -c amsterdam -f garden
Start loading data for -c amsterdam -f garden
Loading amsterdam (Garden)... 610 listing(s)
Loading is done. 610 listing(s) loaded for amsterdam (Garden).
> top -c amsterdam -f garden -n 10
...
> exit
```

(The numbers above are only an illustration.)

Each city and feature combination has its own snapshot. Loading the same combination again replaces its snapshot only if the new load succeeds. If it fails, the previous data stays in use.

## Running the tests

```bash
dotnet test
```

The repository uses Microsoft.Testing.Platform as the test runner (set in `global.json`).

## Project structure

The solution (`RealEstateAgentRanking.slnx`) follows a layered (clean architecture) layout. Dependencies point inward, toward the domain:

| Project | Responsibility |
|---|---|
| `RealEstateAgentRanking.Domain` | `Agent`, `Listing` and `AgentRanking`: counting listings per agent and ordering agents. No external dependencies. |
| `RealEstateAgentRanking.Application` | `RankingSession` loads listings into per-query snapshots and returns rankings. |
| `RealEstateAgentRanking.Infrastructure` | Funda adapter: `FundaApiListingSource` implements `IListingSource` over HTTP, with paging, rate limiting and retries. |
| `RealEstateAgentRanking.CLI` | Entry point: reads configuration, wires up dependency injection and runs the interactive command shell. |
| `tests/*` | xUnit test projects for the Domain, Application, Infrastructure and CLI layers. |

Package versions are managed centrally in `Directory.Packages.props`. Shared build settings (target framework) are in `Directory.Build.props`.

## AI usage

[Claude Code](https://claude.com/claude-code) with the Claude Opus 5.5 model was used only for these tasks:

- writing unit tests and documentation
- code review
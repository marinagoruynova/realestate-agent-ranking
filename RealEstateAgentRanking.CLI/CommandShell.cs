using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Application.Ranking;

namespace RealEstateAgentRanking.CLI;

internal sealed class CommandShell(RankingSession rankingSession)
{
    private const string LoadUsage = "load -c <city> -f <feature>";
    private const string TopUsage = "top -c <city> -f <feature> -n <number>";

    private readonly RankingSession _rankingSession = rankingSession;

    public async Task RunAsync()
    {
        Console.WriteLine("Welcome to the Real Estate Agent Ranking CLI!");
        Console.WriteLine("Type 'help' for a list of commands.");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("Exiting the application.");
                return;
            }

            var args = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 0)
            {
                continue;
            }

            try
            {
                switch (args[0].ToLowerInvariant())
                {
                    case "load": await LoadAsync(args[1..]); break;
                    case "top": ShowAgentRanking(args[1..]); break;
                    case "help": ShowHelp(); break;
                    case "exit": Console.WriteLine("Exiting the application."); return;
                    default: Console.WriteLine($"Unknown command: {args[0]}. Type 'help'."); break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ListingSourceException ex)
            {
                Console.WriteLine($"Failed to load listings: {ex.Message}");
            }
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Available commands:");
        Console.WriteLine($"  {LoadUsage} - Load listings. Example: load -c amsterdam -f none");
        Console.WriteLine($"  {TopUsage} - Show the agents with the most listings; run 'load' first. Example: top -c amsterdam -f none -n 10");
        Console.WriteLine($"  {"help"} - Show this help message");
        Console.WriteLine($"  {"exit"} - Exit the application");
        Console.WriteLine();
        Console.WriteLine($"Features: {ListingQueryParser.SupportedFeatures}");
        Console.WriteLine("Example: load -c amsterdam -f garden, then top -c amsterdam -f garden -n 10");
    }

    private async Task LoadAsync(string[] args)
    {
        if (args is not ["-c", var city, "-f", var featureName])
        {
            Console.WriteLine($"Usage: {LoadUsage}");
            return;
        }

        if (!ListingQueryParser.TryParse(city, featureName, out var query, out var error))
        {
            Console.WriteLine(error);
            return;
        }

        Console.WriteLine($"Start loading data for {ListingQueryParser.Format(query)}");

        var loadedItems = 0;

        try
        {
            await foreach (var listingsRead in _rankingSession.LoadListingSnapshotAsync(query))
            {
                loadedItems = listingsRead;
                Console.Write($"\rLoading {query}... {loadedItems} listing(s)");
            }
        }
        finally
        {
            if (loadedItems > 0)
            {
                Console.WriteLine();
            }
        }

        Console.WriteLine($"Loading is done. {loadedItems} listing(s) loaded for {query}.");
    }

    private void ShowAgentRanking(string[] args)
    {
        if (args is not ["-c", var city, "-f", var featureName, "-n", var numberText])
        {
            Console.WriteLine($"Usage: {TopUsage}");
            return;
        }

        if (!ListingQueryParser.TryParse(city, featureName, out var query, out var error))
        {
            Console.WriteLine(error);
            return;
        }

        if (!int.TryParse(numberText, out var count) || count <= 0)
        {
            Console.WriteLine($"Number must be a positive whole number, got '{numberText}'.");
            return;
        }

        if (!_rankingSession.IsLoaded(query))
        {
            Console.WriteLine($"No listings loaded for {query}. Run: load {ListingQueryParser.Format(query)}");
            return;
        }

        var agentsRanking = _rankingSession.GetAgentRanking(query, count);

        var position = 0;

        foreach (var agent in agentsRanking)
        {
            position++;
            Console.WriteLine($"{position}. {agent.AgentName}: {agent.ListingCount} listing(s)");
        }
    }
}

using RealEstateAgentRanking.Application.Ranking;

namespace RealEstateAgentRanking.CLI;

internal class CommandShell
{
    private readonly RankingSession _rankingSession;

    public CommandShell(RankingSession rankingSession)
    {
        _rankingSession = rankingSession;
    }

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
            if (args.Length == 0) continue;

            try 
            {
                switch (args[0].ToLowerInvariant())
                {
                    case "load": await LoadAsync(); break;
                    case "top": ShowAgentRanking(args.Length > 1 ? args[1] : null); break;
                    case "help": ShowHelp(); break;
                    case "exit": Console.WriteLine("Exiting the application."); return;
                    default: Console.WriteLine($"Unknown command: {args[0]}. Type 'help'."); break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (HttpRequestException ex) //TODO: catch more specific exceptions
            {
                Console.WriteLine($"Failed to load listings: {ex.Message}");
            }
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Available commands:");
        Console.WriteLine("  load      - Load listings from Funda");
        Console.WriteLine("  top [n]   - Show the top n agents by number of listings (default 10); run 'load' first");
        Console.WriteLine("  help      - Show this help message");
        Console.WriteLine("  exit      - Exit the application");
    }

    private async Task LoadAsync()
    {
        var loadedItems = 0;

        await foreach (var item in _rankingSession.LoadAsync())
        {
            loadedItems++;
            Console.WriteLine($"Loaded {loadedItems} item(s)");
        }

        Console.WriteLine($"Loading is done. {loadedItems} item(s) loaded.");
    }
    private void ShowAgentRanking(string? arg)
    {
        var count = 10;

        if (arg is not null && !int.TryParse(arg, out count) || count < 0)
        {
            Console.WriteLine($"Usage: top <positive number>");

            return;
        }

        var topN = _rankingSession.GetAgentRanking(count);

        foreach (var agent in topN)
        {
            Console.WriteLine($"{agent.AgentName}: {agent.ListingCount} listing(s)");
        }
    }
}

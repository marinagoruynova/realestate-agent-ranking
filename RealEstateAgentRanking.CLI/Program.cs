using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateAgentRanking.Application;
using RealEstateAgentRanking.CLI;
using RealEstateAgentRanking.Infrastructure;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.local.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var baseUrl = config["Funda:BaseUrl"];
var apiKey = config["Funda:ApiKey"];

if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Configure Funda:BaseUrl and Funda:ApiKey (appsettings.local.json or Funda__ApiKey envvar).");
    return 1;
}

using var provider = new ServiceCollection()
    .AddInfrastructure(baseUrl, apiKey)
    .AddApplication()
    .AddSingleton<CommandShell>()
    .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });

var commandShell = provider.GetRequiredService<CommandShell>();

await commandShell.RunAsync();

return 0;
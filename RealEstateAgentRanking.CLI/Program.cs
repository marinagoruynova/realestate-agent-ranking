using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateAgentRanking.Application;
using RealEstateAgentRanking.CLI;
using RealEstateAgentRanking.Infrastructure;
using RealEstateAgentRanking.Infrastructure.Funda;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.local.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var fundaOptions = new FundaOptions(config["Funda:BaseUrl"] ?? "", config["Funda:ApiKey"] ?? "");

var configErrors = fundaOptions.Validate();
if (configErrors.Count > 0)
{
    foreach (var error in configErrors)
    {
        Console.Error.WriteLine(error);
    }

    Console.Error.WriteLine("Set them in appsettings.local.json or as Funda__BaseUrl / Funda__ApiKey environment variables.");
    return 1;
}

using var provider = new ServiceCollection()
    .AddInfrastructure(fundaOptions)
    .AddApplication()
    .AddScoped<CommandShell>()
    .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });

using var scope = provider.CreateScope();
var commandShell = scope.ServiceProvider.GetRequiredService<CommandShell>();

await commandShell.RunAsync();

return 0;

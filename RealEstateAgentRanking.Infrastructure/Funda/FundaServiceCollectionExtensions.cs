using Microsoft.Extensions.DependencyInjection;

using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaServiceCollectionExtensions
{
    public static void AddFundaDataSource(this IServiceCollection services, string apiBaseAddress, string apiKey)
    {
        services.AddSingleton<IListingSource, FundaApiListingSource>();
        services.AddSingleton(sp =>
        {
            return new FundaApiOptions(apiKey);
        });


        services.AddHttpClient<FundaHttpClient>(c =>
        {
            c.BaseAddress = new Uri(apiBaseAddress);
            c.DefaultRequestHeaders.Add("Accept", "application/json");
        });
    }
}

using Microsoft.Extensions.DependencyInjection;
using RealEstateAgentRanking.Infrastructure.Funda;

namespace RealEstateAgentRanking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, FundaOptions fundaOptions)
    {
        services.AddFundaDataSource(fundaOptions);
        return services;
    }
}

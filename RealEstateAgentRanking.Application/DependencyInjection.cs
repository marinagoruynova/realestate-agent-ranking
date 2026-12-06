using Microsoft.Extensions.DependencyInjection;
using RealEstateAgentRanking.Application.Ranking;

namespace RealEstateAgentRanking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<RankingSession>();
        return services;
    }
}

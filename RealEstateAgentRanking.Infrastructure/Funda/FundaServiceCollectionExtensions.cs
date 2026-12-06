using System.Net;
using System.Threading.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaServiceCollectionExtensions
{
    public const string HttpClientName = "Funda";

    public static void AddFundaDataSource(this IServiceCollection services, string apiBaseAddress, string apiKey)
    {
        services.AddSingleton<IListingSource, FundaApiListingSource>();
        services.AddSingleton(sp =>
        {
            return new FundaApiOptions(apiKey);
        });

        services.AddSingleton(_ => new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 90,
            Window = TimeSpan.FromMinutes(1),
            SegmentsPerWindow = 6,
            QueueLimit = int.MaxValue,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            AutoReplenishment = true
        }));

        services.AddHttpClient<IFundaHttpClient, FundaHttpClient>(c =>
        {
            c.BaseAddress = new Uri(apiBaseAddress);
            c.DefaultRequestHeaders.Add("Accept", "application/json");
            c.Timeout = Timeout.InfiniteTimeSpan;
        })
        .AddResilienceHandler("funda", (builder, context) =>
        {
            var limiter = context.ServiceProvider.GetRequiredService<SlidingWindowRateLimiter>();

            builder
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 5,
                    Delay = TimeSpan.FromSeconds(2),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    ShouldHandle = args => ValueTask.FromResult(HttpClientResiliencePredicates.IsTransient(args.Outcome) ||
                        args.Outcome.Result?.StatusCode == HttpStatusCode.Unauthorized)
                })
                .AddRateLimiter(limiter)
                .AddTimeout(TimeSpan.FromSeconds(10));
        });
    }
}

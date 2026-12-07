using System.Net;
using System.Threading.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaServiceCollectionExtensions
{
    public static void AddFundaDataSource(this IServiceCollection services, string apiBaseAddress, string apiKey)
    {
        services.AddScoped<IListingSource, FundaApiListingSource>();
        services.AddSingleton(sp => new FundaApiOptions(apiKey));

        services.AddHttpClient<IFundaHttpClient, FundaHttpClient>(c =>
        {
            c.BaseAddress = new Uri(apiBaseAddress);
            c.DefaultRequestHeaders.Add("Accept", "application/json");
            c.Timeout = TimeSpan.FromMinutes(5); // set a high timeout for the http client, the actual timeout will be handled by the resilience handler
        })
        .AddResilienceHandler("funda", (builder, context) =>
        {
            var limiter = new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 90, // funda allows 100 requests per minute, keep it a bit lower to avoid hitting the limit
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6,
                QueueLimit = int.MaxValue,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            });

            context.OnPipelineDisposed(limiter.Dispose);

            builder
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 5,
                    Delay = TimeSpan.FromSeconds(2),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    ShouldHandle = args => ValueTask.FromResult(HttpClientResiliencePredicates.IsTransient(args.Outcome) ||
                        args.Outcome.Result?.StatusCode == HttpStatusCode.Unauthorized) // funda returns 401 when the rate limit is hit, treat it as a transient error and retry
                })
                .AddRateLimiter(limiter)
                .AddTimeout(TimeSpan.FromSeconds(10));
        });
    }
}

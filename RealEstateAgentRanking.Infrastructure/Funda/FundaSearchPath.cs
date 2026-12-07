using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaSearchPath
{
    /// <summary>Converts a <see cref="ListingQuery"/> into a Funda search path string.</summary>
    public static string ToFundaSearchPath(this ListingQuery query)
    {
        var city = Uri.EscapeDataString(query.City);

        return query.Feature switch
        {
            ListingFeature.None => $"/{city}/",
            ListingFeature.Garden => $"/{city}/tuin/",
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.Feature, "Unsupported feature"),
        };
    }
}

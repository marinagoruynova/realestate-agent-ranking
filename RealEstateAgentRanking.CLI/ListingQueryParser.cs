using System.Diagnostics.CodeAnalysis;
using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.CLI;

/// <summary>
/// Builds a <see cref="ListingQuery"/> from the city and feature a user typed.
/// </summary>
internal static class ListingQueryParser
{
    private static readonly Dictionary<string, ListingFeature> FeatureNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["none"] = ListingFeature.None,
        ["garden"] = ListingFeature.Garden,
    };

    /// <summary>Feature words to show in help and error messages.</summary>
    public static string SupportedFeatures => string.Join(", ", FeatureNames.Keys);

    /// <summary>
    /// Parses a city and feature name into a <see cref="ListingQuery"/>. Returns false if the feature name is unknown.
    /// </summary>
    public static bool TryParse(
        string city,
        string featureName,
        [NotNullWhen(true)] out ListingQuery? query,
        [NotNullWhen(false)] out string? error)
    {
        query = null;

        if (!FeatureNames.TryGetValue(featureName, out var feature))
        {
            error = $"Unknown feature '{featureName}'. Supported: {SupportedFeatures}.";
            return false;
        }

        query = new ListingQuery(city, feature);
        error = null;
        return true;
    }

    /// <summary>
    /// Formats a query back into the arguments a user would type, e.g. <c>-c amsterdam -f garden</c>.
    /// </summary>
    public static string Format(ListingQuery query)
    {
        var featureName = FeatureNames.First(f => f.Value == query.Feature).Key;

        return $"-c {query.City} -f {featureName}";
    }
}

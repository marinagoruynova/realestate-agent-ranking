namespace RealEstateAgentRanking.Application.Listings;

/// <summary>
/// Query for listings, consisting of a city name and an optional feature filter.
/// </summary>
public sealed record ListingQuery
{
    /// <summary>City name, trimmed and lower-cased.</summary>
    public string City { get; }

    /// <summary>Feature filter, or <see cref="ListingFeature.None"/> for all listings in the city.</summary>
    public ListingFeature Feature { get; }

    public ListingQuery(string city, ListingFeature feature = ListingFeature.None)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        if (!Enum.IsDefined(feature))
        {
            throw new ArgumentOutOfRangeException(nameof(feature), feature, "Unknown listing feature.");
        }

        City = city.Trim().ToLowerInvariant();
        Feature = feature;
    }

    public override string ToString() =>
        Feature == ListingFeature.None ? City : $"{City} ({Feature})";
}

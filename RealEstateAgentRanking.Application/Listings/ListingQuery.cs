namespace RealEstateAgentRanking.Application.Listings;

/// <summary>
/// What to search for: a city and at most one feature filter.
/// </summary>
/// <remarks>
/// A record, so two queries with the same city and feature are equal. This lets a query
/// be used as the key for its loaded snapshot.
/// </remarks>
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

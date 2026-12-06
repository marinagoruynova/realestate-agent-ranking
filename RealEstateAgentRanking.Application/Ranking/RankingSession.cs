using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Domain;

namespace RealEstateAgentRanking.Application.Ranking;

/// <summary>
/// Loads listings from an <see cref="IListingSource"/> into snapshots, one per <see cref="ListingQuery"/>,
/// and ranks real estate agents by their number of listings.
/// </summary>
public sealed class RankingSession(IListingSource listingSource)
{
    private readonly Dictionary<ListingQuery, Dictionary<int, Agent>> _snapshots = new();

    /// <summary>
    /// Returns whether listings for <paramref name="query"/> have been loaded.
    /// </summary>
    public bool IsLoaded(ListingQuery query) => _snapshots.ContainsKey(query);

    public async IAsyncEnumerable<ListingRecord> LoadListingSnapshotAsync(
        ListingQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var builder = new ListingSnapshotBuilder();

        await foreach (var listing in listingSource.GetListingsAsync(query, cancellationToken))
        {
            builder.Add(listing);

            yield return listing;
        }

        _snapshots[query] = builder.Build();
    }

    /// <summary>
    /// Returns up to <paramref name="topN"/> agents with the most listings for <paramref name="query"/>, highest first.
    /// </summary>
    /// <exception cref="InvalidOperationException">Listings for <paramref name="query"/> have not been loaded.</exception>
    public IReadOnlyList<AgentRanking> GetAgentRanking(ListingQuery query, int topN)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(topN);

        if (!_snapshots.TryGetValue(query, out var snapshot))
            throw new InvalidOperationException($"No listings loaded for {query}. Call LoadListingSnapshotAsync first.");

        return snapshot.Values
            .OrderByDescending(agent => agent.ListingsCount)
            .Take(topN)
            .Select(agent => new AgentRanking(agent.Id, agent.Name, agent.ListingsCount))
            .ToList();
    }
}

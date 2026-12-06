using RealEstateAgentRanking.Domain;

namespace RealEstateAgentRanking.Application.Ranking;

/// <summary>
/// Loads listings from an <see cref="IListingSource"/> to snapshot and ranks real estate agents.
/// </summary>
public sealed class RankingSession(IListingSource listingSource)
{
    private Dictionary<int, Agent>? _snapshot;

    /// <summary>
    /// Loads listings from the listing source and builds a snapshot of agents with their listings.
    /// </summary>
    public async IAsyncEnumerable<ListingRecord> LoadAsync()
    {
        var builder = new ListingSnapshotBuilder();

        await foreach (var listing in listingSource.GetListingsAsync("amsterdam", "tuin", CancellationToken.None))
        {
            builder.Add(listing);

            yield return listing;
        }

        _snapshot = builder.Build();
    }

    /// <summary>
    /// Returns the agents with the most listings, highest first.
    /// </summary>
    public IReadOnlyList<AgentRanking> GetAgentRanking(int topN)
    {
        if (_snapshot == null) throw new InvalidOperationException("LoadAsync must be called before GetAgentRanking.");

        return _snapshot.OrderByDescending(x => x.Value.ListingsCount)
            .Take(topN)
            .Select(x => new AgentRanking(x.Key, x.Value.Name, x.Value.ListingsCount))
            .ToList();
    }
}

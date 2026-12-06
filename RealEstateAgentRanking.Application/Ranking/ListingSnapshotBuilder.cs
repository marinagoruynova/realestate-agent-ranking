using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Domain;

namespace RealEstateAgentRanking.Application.Ranking;

/// <summary>
/// Collects listing records per agent and builds an immutable ranking snapshot from them.
/// </summary>
internal sealed class ListingSnapshotBuilder
{
    private readonly Dictionary<int, Agent> _agents = new();

    /// <summary>
    /// Adds a listing to its agent, creating the agent the first time it is seen.
    /// </summary>
    public void Add(ListingRecord listingRecord)
    {
        if (!_agents.TryGetValue(listingRecord.AgentId, out var agent))
        {
            agent = new Agent { Id = listingRecord.AgentId, Name = listingRecord.AgentName };
            _agents.Add(agent.Id, agent);
        }

        agent.AddListing(new Listing(listingRecord.ListingId, listingRecord.AgentId, listingRecord.Address));
    }

    /// <summary>
    /// Returns the agents ranked by listing count, highest first; ties are ordered by agent ID.
    /// The result is immutable: later calls to <see cref="Add"/> do not change it.
    /// </summary>
    public IReadOnlyList<AgentRanking> Build() =>
        _agents.Values
            .Select(agent => new AgentRanking(agent.Id, agent.Name, agent.ListingsCount))
            .OrderByDescending(ranking => ranking.ListingCount)
            .ThenBy(ranking => ranking.AgentId)
            .ToList()
            .AsReadOnly();
}

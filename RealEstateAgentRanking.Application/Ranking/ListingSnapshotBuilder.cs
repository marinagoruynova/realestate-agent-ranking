using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Domain;

namespace RealEstateAgentRanking.Application.Ranking;

/// <summary>
/// Collects listing records into a snapshot of agents, each with their own listings.
/// </summary>
internal sealed class ListingSnapshotBuilder
{
    private readonly Dictionary<int, Agent> _agents = new Dictionary<int, Agent>();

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
    /// Returns the collected agents, keyed by agent ID.
    /// </summary>
    public Dictionary<int, Agent> Build()
    {
        return _agents;
    }
}

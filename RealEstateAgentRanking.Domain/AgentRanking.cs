namespace RealEstateAgentRanking.Domain;

public sealed record RankedAgent(int AgentId, string AgentName, int ListingCount);

public class AgentRanking
{
    private readonly IReadOnlyList<RankedAgent> _agents;

    public AgentRanking(IEnumerable<Agent> agents)
    {
        ArgumentNullException.ThrowIfNull(agents);

        _agents = agents
            .Select(agent => new RankedAgent(agent.Id, agent.Name, agent.ListingsCount))
            .OrderByDescending(agent => agent.ListingCount)
            .ThenBy(agent => agent.AgentId)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<RankedAgent> GetTop(int topN)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(topN);
        return _agents.Take(topN).ToList().AsReadOnly();
    }
}

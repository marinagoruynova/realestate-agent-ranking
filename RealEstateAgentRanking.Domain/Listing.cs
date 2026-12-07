namespace RealEstateAgentRanking.Domain;

public class Listing
{
    public string Id { get; init; }
    public int AgentId { get; init; }
    public string? Address { get; init; }
    public Listing(string id, int agentId, string? address)
    {
        Id = id;
        AgentId = agentId;
        Address = address;
    }
}

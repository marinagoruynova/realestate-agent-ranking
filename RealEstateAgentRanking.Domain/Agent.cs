namespace RealEstateAgentRanking.Domain;

public class Agent
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    private readonly Dictionary<string, Listing> _listings = [];

    public int ListingsCount => _listings.Count;

    public void AddListing(Listing listing)
    {
        if (listing.AgentId != Id)
        {
            throw new ArgumentException($"Listing agent id {listing.AgentId} does not match agent id {Id}");
        }

        _listings.TryAdd(listing.Id, listing);
    }
}

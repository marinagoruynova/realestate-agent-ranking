namespace RealEstateAgentRanking.Domain;

public class Agent
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    private readonly Dictionary<string, Listing> _listings = new Dictionary<string, Listing>();

    public int ListingsCount => _listings.Count;

    public void AddListing(Listing listing)
    {
        _listings.TryAdd(listing.Id, listing);
    }
}

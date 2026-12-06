using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Application.Ranking;
using RealEstateAgentRanking.Domain;

namespace RealEstateAgentRanking.Application.Tests.Ranking;

public sealed class ListingSnapshotBuilderTests
{
    private readonly ListingSnapshotBuilder _builder = new();

    [Fact]
    public void Build_WithNoListings_ReturnsEmptySnapshot()
    {
        Assert.Empty(_builder.Build().GetTop(int.MaxValue));
    }

    [Fact]
    public void Add_FirstListingForAgent_CreatesAgentFromRecord()
    {
        _builder.Add(Listing("1", agentId: 1, "De Vries Makelaardij"));

        Assert.Equal([new RankedAgent(1, "De Vries Makelaardij", 1)], _builder.Build().GetTop(int.MaxValue));
    }

    [Fact]
    public void Add_SeveralListingsForSameAgent_CountsAllOnOneAgent()
    {
        _builder.Add(Listing("1", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("2", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("3", agentId: 1, "De Vries Makelaardij"));

        Assert.Equal([new RankedAgent(1, "De Vries Makelaardij", 3)], _builder.Build().GetTop(int.MaxValue));
    }

    [Fact]
    public void Add_ListingsForDifferentAgents_CreatesSeparateAgents()
    {
        _builder.Add(Listing("1", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("2", agentId: 2, "Jansen Makelaars"));
        _builder.Add(Listing("3", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("4", agentId: 3, "Bakker Wonen"));

        Assert.Equal(
            [
                new RankedAgent(1, "De Vries Makelaardij", 2),
                new RankedAgent(2, "Jansen Makelaars", 1),
                new RankedAgent(3, "Bakker Wonen", 1),
            ],
            _builder.Build().GetTop(int.MaxValue));
    }

    [Fact]
    public void Build_OrdersByListingCountDescending_ThenByAgentId()
    {
        _builder.Add(Listing("1", agentId: 3, "Bakker Wonen"));
        _builder.Add(Listing("2", agentId: 2, "Jansen Makelaars"));
        _builder.Add(Listing("3", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("4", agentId: 2, "Jansen Makelaars"));

        Assert.Equal([2, 1, 3], _builder.Build().GetTop(int.MaxValue).Select(r => r.AgentId));
    }

    [Fact]
    public void Build_ThenAdd_DoesNotChangeReturnedSnapshot()
    {
        _builder.Add(Listing("1", agentId: 1, "De Vries Makelaardij"));
        var snapshot = _builder.Build();

        _builder.Add(Listing("2", agentId: 1, "De Vries Makelaardij"));
        _builder.Add(Listing("3", agentId: 2, "Jansen Makelaars"));

        Assert.Equal([new RankedAgent(1, "De Vries Makelaardij", 1)], snapshot.GetTop(int.MaxValue));
    }

    private static ListingRecord Listing(string listingId, int agentId, string agentName) =>
        new(listingId, agentId, agentName, $"Street {listingId}");
}

namespace RealEstateAgentRanking.Domain.Tests;

public sealed class AgentTests
{
    private readonly Agent _agent = new() { Id = 1, Name = "De Vries Makelaardij" };

    [Fact]
    public void NewAgent_HasNoListings()
    {
        Assert.Equal(0, _agent.ListingsCount);
    }

    [Fact]
    public void AddListing_DifferentListings_CountsEach()
    {
        _agent.AddListing(new Listing("a", 1, "Damrak 1"));
        _agent.AddListing(new Listing("b", 1, "Rokin 2"));

        Assert.Equal(2, _agent.ListingsCount);
    }

    [Fact]
    public void AddListing_SameListingTwice_CountsItOnce()
    {
        _agent.AddListing(new Listing("a", 1, "Damrak 1"));
        _agent.AddListing(new Listing("a", 1, "Damrak 1"));

        Assert.Equal(1, _agent.ListingsCount);
    }

    [Fact]
    public void AddListing_ListingOfAnotherAgent_Throws()
    {
        var otherAgentsListing = new Listing("a", 2, "Damrak 1");

        Assert.Throws<ArgumentException>(() => _agent.AddListing(otherAgentsListing));
    }

    [Fact]
    public void AddListing_ListingOfAnotherAgent_IsNotCounted()
    {
        _agent.AddListing(new Listing("a", 1, "Damrak 1"));

        Assert.Throws<ArgumentException>(() => _agent.AddListing(new Listing("b", 2, "Rokin 2")));

        Assert.Equal(1, _agent.ListingsCount);
    }
}

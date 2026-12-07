namespace RealEstateAgentRanking.Domain.Tests;

public sealed class AgentRankingTests
{
    [Fact]
    public void GetTop_OrdersByListingCountDescending_ThenByAgentId()
    {
        var ranking = new AgentRanking(
        [
            AgentWithListings(3, "Bakker Wonen", 1),
            AgentWithListings(2, "Jansen Makelaars", 2),
            AgentWithListings(1, "De Vries Makelaardij", 1),
        ]);

        Assert.Equal(
            [
                new RankedAgent(2, "Jansen Makelaars", 2),
                new RankedAgent(1, "De Vries Makelaardij", 1),
                new RankedAgent(3, "Bakker Wonen", 1),
            ],
            ranking.GetTop(10));
    }

    [Fact]
    public void GetTop_ReturnsAtMostTopNAgents()
    {
        var ranking = new AgentRanking(
        [
            AgentWithListings(1, "De Vries Makelaardij", 1),
            AgentWithListings(2, "Jansen Makelaars", 2),
        ]);

        var top = ranking.GetTop(1);

        Assert.Equal(2, Assert.Single(top).AgentId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetTop_WhenTopNNotPositive_Throws(int topN)
    {
        var ranking = new AgentRanking([]);

        Assert.Throws<ArgumentOutOfRangeException>(() => ranking.GetTop(topN));
    }

    [Fact]
    public void AgentChangedAfterRanking_DoesNotChangeRanking()
    {
        var agent = AgentWithListings(1, "De Vries Makelaardij", 1);
        var ranking = new AgentRanking([agent]);

        agent.AddListing(new Listing("extra", 1, "Damrak 99"));

        Assert.Equal(1, Assert.Single(ranking.GetTop(10)).ListingCount);
    }

    private static Agent AgentWithListings(int id, string name, int listingCount)
    {
        var agent = new Agent { Id = id, Name = name };

        for (var i = 0; i < listingCount; i++)
        {
            agent.AddListing(new Listing($"{id}-{i}", id, $"Straat {i}"));
        }

        return agent;
    }
}

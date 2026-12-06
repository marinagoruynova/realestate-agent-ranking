using NSubstitute;
using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Application.Ranking;

namespace RealEstateAgentRanking.Application.Tests.Ranking;

public sealed class RankingSessionTests
{
    private static readonly ListingQuery Amsterdam = new("amsterdam");
    private static readonly ListingQuery AmsterdamWithGarden = new("amsterdam", ListingFeature.Garden);

    private readonly IListingSource _listingSource = Substitute.For<IListingSource>();
    private readonly RankingSession _session;

    public RankingSessionTests()
    {
        _session = new RankingSession(_listingSource);
    }

    [Fact]
    public async Task LoadAsync_YieldsAllListingsFromSource()
    {
        GivenListings(Amsterdam, Listing("1", 1), Listing("2", 2));
        var yielded = new List<ListingRecord>();

        await foreach (var listing in _session.LoadAsync(Amsterdam, TestContext.Current.CancellationToken))
        {
            yielded.Add(listing);
        }

        Assert.Equal(["1", "2"], yielded.Select(l => l.ListingId).ToList());
    }

    [Fact]
    public async Task LoadAsync_WhenFullyEnumerated_MarksQueryAsLoaded()
    {
        GivenListings(Amsterdam, Listing("1", agentId: 1));

        await LoadAsync(Amsterdam);

        Assert.True(_session.IsLoaded(Amsterdam));
    }

    [Fact]
    public async Task LoadAsync_GroupsListingsByAgent()
    {
        GivenListings(Amsterdam,
            Listing("1", agentId: 1, "De Vries Makelaardij"),
            Listing("2", agentId: 2, "Jansen Makelaars"),
            Listing("3", agentId: 2, "Jansen Makelaars"));

        await LoadAsync(Amsterdam);

        var ranking = _session.GetAgentRanking(Amsterdam, topN: 10);
        Assert.Equal(
            [new AgentRanking(2, "Jansen Makelaars", 2), new AgentRanking(1, "De Vries Makelaardij", 1)],
            ranking);
    }

    [Fact]
    public async Task LoadAsync_WhenEnumerationStopsEarly_DoesNotStoreSnapshot()
    {
        GivenListings(Amsterdam, Listing("1", agentId: 1), Listing("2", agentId: 2));

        await foreach (var _ in _session.LoadAsync(Amsterdam, TestContext.Current.CancellationToken))
        {
            break;
        }

        Assert.False(_session.IsLoaded(Amsterdam));
    }

    [Fact]
    public async Task LoadAsync_WhenSourceFails_DoesNotStoreSnapshot()
    {
        _listingSource
            .GetListingsAsync(Amsterdam, Arg.Any<CancellationToken>())
            .Returns(_ => FailAfter(Listing("1", agentId: 1)));

        await Assert.ThrowsAsync<HttpRequestException>(() => LoadAsync(Amsterdam));

        Assert.False(_session.IsLoaded(Amsterdam));
    }

    [Fact]
    public async Task LoadAsync_SecondLoad_ReplacesSnapshot()
    {
        GivenListings(Amsterdam, Listing("1", agentId: 1));
        await LoadAsync(Amsterdam);

        GivenListings(Amsterdam, Listing("1", agentId: 1), Listing("2", agentId: 1));
        await LoadAsync(Amsterdam);

        var ranking = _session.GetAgentRanking(Amsterdam, topN: 10);
        Assert.Equal(2, Assert.Single(ranking).ListingCount);
    }

    [Fact]
    public async Task LoadAsync_OnlyMarksTheLoadedQuery()
    {
        GivenListings(Amsterdam, Listing("1", agentId: 1));

        await LoadAsync(Amsterdam);

        Assert.True(_session.IsLoaded(Amsterdam));
        Assert.False(_session.IsLoaded(AmsterdamWithGarden));
        _ = _listingSource.Received(1).GetListingsAsync(Amsterdam, Arg.Any<CancellationToken>());
    }

    private static ListingRecord Listing(string listingId, int agentId, string agentName = "Agent") =>
        new(listingId, agentId, agentName, $"Street {listingId}");


    private void GivenListings(ListingQuery query, params ListingRecord[] listings) =>
        _listingSource
            .GetListingsAsync(query, Arg.Any<CancellationToken>())
            .Returns(_ => AsAsyncEnumerable(listings));


    private static async IAsyncEnumerable<ListingRecord> AsAsyncEnumerable(IEnumerable<ListingRecord> listings)
    {
        foreach (var listing in listings)
        {
            await Task.Yield();
            yield return listing;
        }
    }

    private static async IAsyncEnumerable<ListingRecord> FailAfter(params ListingRecord[] listings)
    {
        foreach (var listing in listings)
        {
            await Task.Yield();
            yield return listing;
        }

        throw new HttpRequestException("Data source unavailable");
    }

    private async Task LoadAsync(ListingQuery query)
    {
        await foreach (var _ in _session.LoadAsync(query, TestContext.Current.CancellationToken))
        {
        }
    }
}

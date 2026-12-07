using NSubstitute;
using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda;
using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Tests.Funda;

public class FundaApiListingSourceTests
{
    private readonly IFundaHttpClient _fundaHttpClient = Substitute.For<IFundaHttpClient>();
    private readonly FundaApiListingSource _listingSource;

    public FundaApiListingSourceTests()
    { 
        _listingSource = new FundaApiListingSource(_fundaHttpClient);
    }

    [Fact]
    public async Task GetListingsAsync_ReadsAllPagesInOrder()
    {
        GivenPage(current: 1, total: 3, Dto("a", agentId: 1), Dto("b", agentId: 2));
        GivenPage(current: 2, total: 3, Dto("c", agentId: 1));
        GivenPage(current: 3, total: 3, Dto("d", agentId: 3));

        var listings = await LoadAllAsync();

        Assert.Equal(["a", "b", "c", "d"], listings.Select(l => l.ListingId));
        await _fundaHttpClient.Received(1).GetPageAsync(Arg.Any<string>(), 1, Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _fundaHttpClient.Received(1).GetPageAsync(Arg.Any<string>(), 2, Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _fundaHttpClient.Received(1).GetPageAsync(Arg.Any<string>(), 3, Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetListingsAsync_StopsAfterLastPage()
    {
        GivenPage(current: 1, total: 1, Dto("a", agentId: 1));

        await LoadAllAsync();

        await _fundaHttpClient.Received(1).GetPageAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _fundaHttpClient.DidNotReceive().GetPageAsync(Arg.Any<string>(), 2, Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetListingsAsync_EmptyResult_ReturnsNoListings()
    {
        GivenPage(current: 1, total: 1);

        var listings = await LoadAllAsync();

        Assert.Empty(listings);
        await _fundaHttpClient.Received(1).GetPageAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }


    [Fact]
    public async Task GetListingsAsync_EmptyPageInTheMiddle_ContinuesToNextPage()
    {
        GivenPage(current: 1, total: 3, Dto("a", agentId: 1));
        GivenPage(current: 2, total: 3);
        GivenPage(current: 3, total: 3, Dto("c", agentId: 1));

        var listings = await LoadAllAsync();

        Assert.Equal(["a", "c"], listings.Select(l => l.ListingId));
    }

    [Fact]
    public async Task GetListingsAsync_NullListingOnPage_IsSkipped()
    {
        GivenPage(current: 1, total: 1, Dto("a", agentId: 1), null!, Dto("b", agentId: 2));

        var listings = await LoadAllAsync();

        Assert.Equal(["a", "b"], listings.Select(l => l.ListingId));
    }

    private void GivenPage(int current, int total, params ListingDto[] listings) =>
        _fundaHttpClient
            .GetPageAsync(Arg.Any<string>(), current, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new ApiResponseDto
            {
                Objects = listings,
                Paging = new PagingDto { HuidigePagina = current, AantalPaginas = total },
            });

    private static ListingDto Dto(string id, int agentId) =>
        new() { Id = id, MakelaarId = agentId, MakelaarNaam = $"Makelaar {agentId}", Adres = $"Straat {id}" };

    private async Task<List<ListingRecord>> LoadAllAsync() =>
        await _listingSource
            .GetListingsAsync(new ListingQuery("amsterdam"), TestContext.Current.CancellationToken)
            .ToListAsync(TestContext.Current.CancellationToken);
}

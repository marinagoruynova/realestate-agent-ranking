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
    public async Task GetListingsAsync_ReturnsListingsFromFundaApi()
    {
        _fundaHttpClient
            .GetPageAsync("/amsterdam/", 1, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new ApiResponseDto
            {
                Objects =
                [
                    new ListingDto { Id = "a", MakelaarId = 1, MakelaarNaam = "De Vries Makelaardij", Adres = "Damrak 1" },
                    new ListingDto { Id = "b", MakelaarId = 2, MakelaarNaam = "Jansen Makelaars", Adres = "Rokin 2" },
                ],
                Paging = new PagingDto { HuidigePagina = 1, AantalPaginas = 1 },
            });

        var listings = await _listingSource
            .GetListingsAsync(new ListingQuery("amsterdam"), TestContext.Current.CancellationToken)
            .ToListAsync(TestContext.Current.CancellationToken);

        Assert.Equal(
            [
                new ListingRecord("a", 1, "De Vries Makelaardij", "Damrak 1"),
                new ListingRecord("b", 2, "Jansen Makelaars", "Rokin 2"),
            ],
            listings);
    }
}

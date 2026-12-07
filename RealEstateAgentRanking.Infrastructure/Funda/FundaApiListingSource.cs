using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal class FundaApiListingSource : IListingSource
{
    private const int pagesize = 25;
    private readonly IFundaHttpClient _fundaHttpClient;

    public FundaApiListingSource(IFundaHttpClient fundaHttpClient)
    {
        _fundaHttpClient = fundaHttpClient;
    }

    public async IAsyncEnumerable<ListingRecord> GetListingsAsync(ListingQuery query, CancellationToken cancellationToken = default)
    {
        var listings = new List<ListingRecord>();

        var page = 1;
        var hasNextPage = true;

        while (hasNextPage)
        {
            var filterQuery = query.ToFundaSearchPath();
            var data = await _fundaHttpClient.GetPageAsync(filterQuery, page, pagesize, cancellationToken);

            foreach (var x in data.Objects)
            {
                if (x is not null)
                    yield return new ListingRecord(x.Id, x.MakelaarId, x.MakelaarNaam, x.Adres);
            }

            hasNextPage = data.Paging.HuidigePagina < data.Paging.AantalPaginas;
            page++;
        }
    }
}

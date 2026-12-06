using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal class FundaApiListingSource : IListingSource
{
    private const int pagesize = 25;
    private IHttpClientFactory _httpClientFactory;
    private FundaApiOptions _apiOptions;

    public FundaApiListingSource(IHttpClientFactory httpClientFactory, FundaApiOptions apiOptions)
    {
        _httpClientFactory = httpClientFactory;
        _apiOptions = apiOptions;
    }

    public async IAsyncEnumerable<ListingRecord> GetListingsAsync(ListingQuery query, CancellationToken cancellationToken = default)
    {
        var listings = new List<ListingRecord>();

        var page = 1;
        var hasNextPage = true;
        var client = new FundaHttpClient(_httpClientFactory.CreateClient("FundaHttpClient"), _apiOptions.ApiKey);

        while (hasNextPage)
        {
            var filterQuery = query.Build();
            var data = await client.GetPageAsync(filterQuery, page, pagesize, cancellationToken);

            foreach (var x in data.Objects)
            {
                yield return new ListingRecord(x.Id, x.MakelaarId, x.MakelaarNaam, x.Adres);
            }

            hasNextPage = data.Paging.HuidigePagina < data.Paging.AantalPaginas;
            page++;
        }
    }
}

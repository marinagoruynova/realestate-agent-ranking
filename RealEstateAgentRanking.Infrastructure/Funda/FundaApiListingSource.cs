using System.Runtime.CompilerServices;
using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.Infrastructure.Funda;

/// <summary>
/// Funda API listing source that retrieves listings from the Funda feed API.
/// </summary>
internal class FundaApiListingSource(IFundaHttpClient fundaHttpClient) : IListingSource
{
    private const int PageSize = 25;
    private readonly IFundaHttpClient _fundaHttpClient = fundaHttpClient;

    /// <summary>
    /// Gets listings for the given <paramref name="query"/> from the Funda feed API, one page at a time, until all pages have been retrieved.
    /// </summary>
    public async IAsyncEnumerable<ListingRecord> GetListingsAsync(ListingQuery query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = 1;
        var hasNextPage = true;
        var filterQuery = query.ToFundaSearchPath();

        while (hasNextPage)
        {
            var data = await _fundaHttpClient.GetPageAsync(filterQuery, page, PageSize, cancellationToken);

            foreach (var x in data.Objects)
            {
                foreach (var record in FundaListingMapper.Map(x))
                {
                    yield return record;
                }
            }

            hasNextPage = data.Paging.HuidigePagina < data.Paging.AantalPaginas;
            page++;
        }
    }
}

namespace RealEstateAgentRanking.Application.Listings;

public interface IListingSource
{
    IAsyncEnumerable<ListingRecord> GetListingsAsync(ListingQuery query, CancellationToken cancellationToken);
}

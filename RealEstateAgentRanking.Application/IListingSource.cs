namespace RealEstateAgentRanking.Application;

public interface IListingSource
{
    IAsyncEnumerable<ListingRecord> GetListingsAsync(string city, string? filter, CancellationToken cancellationToken);
}

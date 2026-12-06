namespace RealEstateAgentRanking.Infrastructure.Funda.Contracts;

/// <summary>One page of results from the Funda feed API.</summary>
internal sealed class ApiResponseDto
{
    /// <summary>Listings on this page.</summary>
    public required ListingDto[] Objects { get; init; }

    /// <summary>Paging information for the result set.</summary>
    public required PagingDto Paging { get; init; }
}

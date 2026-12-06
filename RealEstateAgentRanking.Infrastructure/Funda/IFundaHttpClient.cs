using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal interface IFundaHttpClient
{
    Task<ApiResponseDto> GetPageAsync(string filterQuery, int page, int pagesize, CancellationToken ct = default);
}

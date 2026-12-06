
using System.Net;
using System.Net.Http.Json;

using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal sealed class FundaHttpClient(HttpClient httpClient, string apiKey)
{
    public async Task<ApiResponseDto> GetPageAsync(string city, string? filter, int page, int pagesize, CancellationToken ct = default)
    {
        var filterQuery = string.IsNullOrWhiteSpace(filter)
            ? $"/{city}/"
            : $"/{city}/{filter}/";

        using var response = await httpClient.GetAsync($"/feeds/Aanbod.svc/json/{apiKey}/?type=koop&zo={filterQuery}&page={page}&pagesize={pagesize}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponseDto>(ct);

        return apiResponse;
    }
}

using System.Net.Http.Json;
using System.Text.Json;
using Polly.Timeout;
using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal sealed class FundaHttpClient(HttpClient httpClient, FundaApiOptions apiOptions) : IFundaHttpClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
    };

    /// <summary>
    /// Fetches one page of listings matching <paramref name="filterQuery"/>.
    /// </summary>
    /// <exception cref="ListingSourceException">
    /// Funda returned a non-success status code or an invalid response, or could not be reached.
    /// </exception>
    public async Task<ApiResponseDto> GetPageAsync(string filterQuery, int page, int pagesize, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filterQuery);
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pagesize);

        var requestUri = $"/feeds/Aanbod.svc/json/{apiOptions.ApiKey}/?type=koop&zo={filterQuery}&page={page}&pagesize={pagesize}";

        try
        {
            using var response = await httpClient.GetAsync(requestUri, ct);

            if (!response.IsSuccessStatusCode)
            {
                throw new ListingSourceException(
                    $"Funda returned {(int)response.StatusCode} ({response.StatusCode}) for '{filterQuery}', page {page}.");
            }

            return await response.Content.ReadFromJsonAsync<ApiResponseDto>(JsonOptions, ct)
                ?? throw new ListingSourceException($"Funda returned an empty response for '{filterQuery}', page {page}.");
        }
        catch (JsonException ex)
        {
            throw new ListingSourceException($"Funda returned invalid data for '{filterQuery}', page {page}: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or TimeoutRejectedException)
        {
            throw new ListingSourceException($"Could not read listings for '{filterQuery}', page {page} from Funda.", ex);
        }
    }
}

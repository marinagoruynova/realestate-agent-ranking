using System.Net;
using System.Text;
using System.Text.Json;
using Polly.Timeout;
using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda;

namespace RealEstateAgentRanking.Infrastructure.Tests.Funda;

public class FundaHttpClientTests
{
    private const string FilterQuery = "/amsterdam/";

    private const string ValidListing = """{ "Id": "a", "MakelaarId": 1, "MakelaarNaam": "Agent A", "Adres": "Street 1" }""";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetPageAsync_ValidResponse_ReturnsPage()
    {
        var client = ClientReturning(HttpStatusCode.OK, Page(ValidListing));

        var page = await client.GetPageAsync(FilterQuery, 1, 25, Ct);

        var listing = Assert.Single(page.Objects);
        Assert.Equal("a", listing.Id);
        Assert.Equal(1, listing.MakelaarId);
        Assert.Equal("Agent A", listing.MakelaarNaam);
        Assert.Equal(1, page.Paging.HuidigePagina);
        Assert.Equal(1, page.Paging.AantalPaginas);
    }

    [Fact]
    public async Task GetPageAsync_NullListingInArray_IsPassedThroughForTheSourceToSkip()
    {
        var client = ClientReturning(HttpStatusCode.OK, Page(ValidListing, "null"));

        var page = await client.GetPageAsync(FilterQuery, 1, 25, Ct);

        Assert.Equal(2, page.Objects.Length);
        Assert.NotNull(page.Objects[0]);
        Assert.Null(page.Objects[1]);
    }

    [Fact]
    public async Task GetPageAsync_NullAddress_IsAccepted()
    {
        var client = ClientReturning(HttpStatusCode.OK, Page("""{ "Id": "a", "MakelaarId": 1, "MakelaarNaam": "Agent A", "Adres": null }"""));

        var page = await client.GetPageAsync(FilterQuery, 1, 25, Ct);

        Assert.Null(Assert.Single(page.Objects).Adres);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task GetPageAsync_NonSuccessStatus_ThrowsListingSourceExceptionWithStatusCode(HttpStatusCode statusCode)
    {
        var client = ClientReturning(statusCode, Page(ValidListing));

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 3, 25, Ct));

        Assert.Contains(((int)statusCode).ToString(System.Globalization.CultureInfo.InvariantCulture), ex.Message, StringComparison.Ordinal);
        Assert.Contains("page 3", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("null")]
    [InlineData(" null ")]
    public async Task GetPageAsync_JsonNullBody_ThrowsListingSourceException(string body)
    {
        var client = ClientReturning(HttpStatusCode.OK, body);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        Assert.Null(ex.InnerException);
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html><body>Service unavailable</body></html>")]
    [InlineData("""{ "Objects": [""")]
    [InlineData("""{ "Objects": "not an array", "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""")]
    public async Task GetPageAsync_MalformedBody_ThrowsListingSourceExceptionWrappingJsonException(string body)
    {
        var client = ClientReturning(HttpStatusCode.OK, body);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        Assert.IsType<JsonException>(ex.InnerException, exactMatch: false);
    }

    [Theory]
    [InlineData("""{ "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""")]
    [InlineData("""{ "Objects": [] }""")]
    [InlineData("""{ "Objects": [], "Paging": { "AantalPaginas": 1 } }""")]
    [InlineData("""{ "Objects": [ { "MakelaarId": 1, "MakelaarNaam": "Agent A" } ], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""")]
    [InlineData("""{ "Objects": [ { "Id": "a", "MakelaarNaam": "Agent A" } ], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""")]
    [InlineData("""{ "Objects": [ { "Id": "a", "MakelaarId": 1 } ], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""")]
    public async Task GetPageAsync_MissingRequiredProperty_ThrowsListingSourceException(string body)
    {
        var client = ClientReturning(HttpStatusCode.OK, body);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        Assert.IsType<JsonException>(ex.InnerException, exactMatch: false);
    }

    [Theory]
    [InlineData("""{ "Objects": null, "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""", "$.Objects")]
    [InlineData("""{ "Objects": [], "Paging": null }""", "$.Paging")]
    [InlineData("""{ "Objects": [ { "Id": null, "MakelaarId": 1, "MakelaarNaam": "Agent A" } ], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""", "$.Objects[0].Id")]
    [InlineData("""{ "Objects": [ { "Id": "a", "MakelaarId": 1, "MakelaarNaam": null } ], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""", "$.Objects[0].MakelaarNaam")]
    public async Task GetPageAsync_NullInNonNullableProperty_ThrowsListingSourceExceptionNamingThePath(string body, string expectedPath)
    {
        var client = ClientReturning(HttpStatusCode.OK, body);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        var jsonException = Assert.IsType<JsonException>(ex.InnerException, exactMatch: false);
        Assert.Equal(expectedPath, jsonException.Path);
        Assert.Contains(expectedPath, ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetPageAsync_NetworkFailure_ThrowsListingSourceExceptionWrappingHttpRequestException()
    {
        var networkError = new HttpRequestException("Connection refused");
        var client = ClientThrowing(networkError);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        Assert.Same(networkError, ex.InnerException);
    }

    [Fact]
    public async Task GetPageAsync_ResilienceTimeout_ThrowsListingSourceExceptionWrappingTimeoutRejectedException()
    {
        var timeout = new TimeoutRejectedException();
        var client = ClientThrowing(timeout);

        var ex = await Assert.ThrowsAsync<ListingSourceException>(() => client.GetPageAsync(FilterQuery, 1, 25, Ct));

        Assert.Same(timeout, ex.InnerException);
    }

    [Fact]
    public async Task GetPageAsync_Cancelled_ThrowsOperationCanceledExceptionUnwrapped()
    {
        using var cts = new CancellationTokenSource();
        var client = CreateClient(async (_, ct) =>
        {
            await cts.CancelAsync();
            ct.ThrowIfCancellationRequested();
            return Response(HttpStatusCode.OK, Page(ValidListing));
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetPageAsync(FilterQuery, 1, 25, cts.Token));
    }

    private static string Page(params string[] listings) =>
        $$"""{ "Objects": [{{string.Join(",", listings)}}], "Paging": { "AantalPaginas": 1, "HuidigePagina": 1 } }""";

    private static FundaHttpClient ClientReturning(HttpStatusCode statusCode, string body) =>
        CreateClient((_, _) => Task.FromResult(Response(statusCode, body)));

    private static FundaHttpClient ClientThrowing(Exception exception) =>
        CreateClient((_, _) => Task.FromException<HttpResponseMessage>(exception));

    private static HttpResponseMessage Response(HttpStatusCode statusCode, string body) =>
        new(statusCode) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static FundaHttpClient CreateClient(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
    {
        var httpClient = new HttpClient(new StubHandler(send)) { BaseAddress = new Uri("https://funda.test/") };
        return new FundaHttpClient(httpClient, new FundaApiOptions("test-key"));
    }

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            send(request, cancellationToken);
    }
}

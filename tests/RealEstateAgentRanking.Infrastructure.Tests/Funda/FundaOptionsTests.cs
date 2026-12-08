using RealEstateAgentRanking.Infrastructure.Funda;

namespace RealEstateAgentRanking.Infrastructure.Tests.Funda;

public class FundaOptionsTests
{
    [Theory]
    [InlineData("https://partnerapi.funda.nl/")]
    [InlineData("http://localhost:5000")]
    public void Validate_ValidSettings_ReturnsNoErrors(string baseUrl)
    {
        var errors = new FundaOptions(baseUrl, "key").Validate();

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("<BASE_URL>")]
    [InlineData("api/feeds")]
    [InlineData("ftp://funda.nl")]
    [InlineData("C:\\temp")]
    public void Validate_InvalidBaseUrl_ReturnsBaseUrlError(string baseUrl)
    {
        var errors = new FundaOptions(baseUrl, "key").Validate();

        var error = Assert.Single(errors);
        Assert.Contains("Funda:BaseUrl", error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingApiKey_ReturnsApiKeyError(string apiKey)
    {
        var errors = new FundaOptions("https://funda.test/", apiKey).Validate();

        var error = Assert.Single(errors);
        Assert.Contains("Funda:ApiKey", error);
    }

    [Fact]
    public void Validate_BothInvalid_ReturnsBothErrors()
    {
        var errors = new FundaOptions("", "").Validate();

        Assert.Equal(2, errors.Count);
    }
}

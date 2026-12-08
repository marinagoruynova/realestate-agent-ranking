namespace RealEstateAgentRanking.Infrastructure.Funda;

/// <summary>
/// Settings for the Funda API, read from the <c>Funda</c> configuration section.
/// </summary>
public sealed record FundaOptions(string BaseUrl, string ApiKey)
{
    /// <summary>
    /// Checks the settings and returns one message per problem; an empty list means the settings are valid.
    /// </summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            errors.Add($"Funda:BaseUrl must be a valid http or https URL, got '{BaseUrl}'.");
        }

        if (string.IsNullOrWhiteSpace(ApiKey))
        {
            errors.Add("Funda:ApiKey is required.");
        }

        return errors;
    }
}

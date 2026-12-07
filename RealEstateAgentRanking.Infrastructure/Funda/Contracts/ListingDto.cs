namespace RealEstateAgentRanking.Infrastructure.Funda.Contracts;

/// <summary>A single property listing as returned by the Funda feed API.</summary>
internal sealed class ListingDto
{
    /// <summary>Property Id.</summary>
    public required string Id { get; init; }

    /// <summary>Agent (makelaar) ID.</summary>
    public required int MakelaarId { get; init; }

    /// <summary>Agent (makelaar) name.</summary>
    public required string MakelaarNaam { get; init; }

    /// <summary>Property address (adres).</summary>
    public string? Adres { get; init; }
}

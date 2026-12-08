namespace RealEstateAgentRanking.Infrastructure.Funda.Contracts;

/// <summary>A single property listing as returned by the Funda feed API.</summary>
internal sealed class ListingDto
{
    /// <summary>Property Id.</summary>
    public string? Id { get; init; }

    /// <summary>Agent (makelaar) ID.</summary>
    public int? MakelaarId { get; init; }

    /// <summary>Agent (makelaar) name.</summary>
    public string? MakelaarNaam { get; init; }

    /// <summary>Property address (adres).</summary>
    public string? Adres { get; init; }

    /// <summary>Nested listing objects. Represents a group of listings under one parent. </summary>
    public List<ListingDto?>? ChildrenObjects { get; set; }
}

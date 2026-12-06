namespace RealEstateAgentRanking.Infrastructure.Funda.Contracts;

/// <summary>Paging information from the Funda feed API.</summary>
internal sealed class PagingDto
{
    /// <summary>Total number of pages (aantal pagina's).</summary>
    public required int AantalPaginas { get; init; }

    /// <summary>Current page number, starting at 1 (huidige pagina).</summary>
    public required int HuidigePagina { get; init; }
}

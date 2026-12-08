using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaListingMapper
{
    public static IEnumerable<ListingRecord> Map(ListingDto? dto)
    {
        if (dto is null) 
        { 
            yield break; 
        }

        if (dto.ChildrenObjects is { Count: > 0 } children)
        {
            foreach (var child in children)
            {
                foreach (var record in MapSingle(child))
                {
                    yield return record;
                }
            }

            yield break;
        }

        foreach (var record in MapSingle(dto))
        {
            yield return record;
        }
    }

    private static IEnumerable<ListingRecord> MapSingle(ListingDto? dto)
    {
        if (dto is null || dto.Id is null || dto.MakelaarId is null || dto.MakelaarNaam is null) {  yield break; }

        yield return new ListingRecord(dto.Id, dto.MakelaarId.Value, dto.MakelaarNaam, dto.Adres);
    }
}

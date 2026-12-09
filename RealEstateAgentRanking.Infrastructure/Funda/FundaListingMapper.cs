using System.Diagnostics.CodeAnalysis;
using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda.Contracts;

namespace RealEstateAgentRanking.Infrastructure.Funda;

internal static class FundaListingMapper
{
    public static bool TryMap(this ListingDto? dto, [NotNullWhen(true)] out ListingRecord? record)
    {
        if (dto is null || dto.Id is null || dto.MakelaarId is null || dto.MakelaarNaam is null) 
        {
            record = null;
            return false;
        }

        record = new ListingRecord(dto.Id, dto.MakelaarId.Value, dto.MakelaarNaam, dto.Adres);
        return true;
    }
}

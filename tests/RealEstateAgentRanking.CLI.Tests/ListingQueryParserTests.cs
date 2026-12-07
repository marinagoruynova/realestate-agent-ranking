using RealEstateAgentRanking.Application.Listings;

namespace RealEstateAgentRanking.CLI.Tests;

public sealed class ListingQueryParserTests
{
    public static TheoryData<ListingFeature> AllFeatures => [.. Enum.GetValues<ListingFeature>()];

    [Theory]
    [MemberData(nameof(AllFeatures))]
    public void Format_EveryFeature_HasACliWord(ListingFeature feature)
    {
        var arguments = ListingQueryParser.Format(new ListingQuery("amsterdam", feature));

        Assert.StartsWith("-c amsterdam -f ", arguments, StringComparison.Ordinal);
    }
}

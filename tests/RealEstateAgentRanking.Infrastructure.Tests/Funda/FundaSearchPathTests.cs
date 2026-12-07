using RealEstateAgentRanking.Application.Listings;
using RealEstateAgentRanking.Infrastructure.Funda;

namespace RealEstateAgentRanking.Infrastructure.Tests.Funda;

public sealed class FundaSearchPathTests
{
    public static IEnumerable<object[]> ToFundaSearchPathTestData()
    {
        yield return new object[] { new ListingQuery("amsterdam", ListingFeature.None), "/amsterdam/" };
        yield return new object[] { new ListingQuery("amsterdam", ListingFeature.Garden), "/amsterdam/tuin/" };
        yield return new object[] { new ListingQuery("den haag", ListingFeature.None), "/den%20haag/" };
        yield return new object[] { new ListingQuery("den haag", ListingFeature.Garden), "/den%20haag/tuin/" };
    }

    [Theory]
    [MemberData(nameof(ToFundaSearchPathTestData))]
    public void ToFundaSearchPath_ReturnsExpectedPath(ListingQuery query, string expectedPath)
    {
        var actualPath = FundaSearchPath.ToFundaSearchPath(query);
        Assert.Equal(expectedPath, actualPath);
    }

    public static TheoryData<ListingFeature> AllFeatures => [.. Enum.GetValues<ListingFeature>()];

    [Theory]
    [MemberData(nameof(AllFeatures))]
    public void ToFundaSearchPath_EveryFeature_HasAFundaPath(ListingFeature feature)
    {
        var path = new ListingQuery("amsterdam", feature).ToFundaSearchPath();

        Assert.StartsWith("/amsterdam/", path, StringComparison.Ordinal);
    }
}

namespace RealEstateAgentRanking.Application.Listings;

/// <summary>
/// Thrown by an <see cref="IListingSource"/> when listings cannot be retrieved,
/// for example because the data source is unavailable or returns an invalid response.
/// </summary>
public sealed class ListingSourceException : Exception
{
    /// <summary>Creates the exception with a message describing the failure.</summary>
    public ListingSourceException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and the exception that caused it.</summary>
    public ListingSourceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

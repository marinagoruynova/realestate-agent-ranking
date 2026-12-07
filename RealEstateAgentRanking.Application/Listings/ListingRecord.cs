namespace RealEstateAgentRanking.Application.Listings;

/// <summary>Represents a listing record with an ID, agent information, and address returned by the data source.</summary>
public sealed record ListingRecord(string ListingId, int AgentId, string AgentName, string? Address);

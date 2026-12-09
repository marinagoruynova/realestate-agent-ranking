# Decisions

A running list of decisions made in this project, with a reason for each.

**Loaded data is kept in memory and reused for the rest of the application run.**

Loading listings from data source takes a long time, because the API is paged and rate-limited. So the data loaded for a particular set of filters (city and feature) is stored in memory (see `RankingSession -> Dictionary<ListingQuery, AgentRanking> _snapshots`) and reused for every later ranking request with the same filters, instead of being loaded again.
Store snapshot data in sorted order so that subsequent requests can retrieve the top results without sorting the data again.


**Loading listings is all-or-nothing, and a failed reload keeps the previous data.**
- If any page fails to load, because of an HTTP error that persists after retries, a response that is not valid JSON, or an empty response the whole load fails and the user has to run `load` again. Listings already read from earlier pages are discarded.
- When data for the same city and feature was loaded before, the new data replaces it only if the new load succeeds. If the new load fails, the previous snapshot stays in use, so the user can keep working with the older data.


**Corrupted data from Funda does not cause data loading or rating construction to fail.**

It has been observed that Funda returns listings containing corrupted or incomplete data. The following cases have been identified:

- Listings without a `MakelaarId` in the root object. Some of these listings contain nested objects, and some of those nested objects may have a `MakelaarId`.
- Listings with child objects where some of the child objects are missing a `MakelaarId`.

The system tries to handle these cases so that valid listings can still be included in the rating process.

The following rules are applied:

- Listings that are null are ignored. 
- Listings with nested objects: The nested objects are treated as separate listings and included in the rating process. The root listing is ignored because it is considered a group of listings rather than an individual listing. 
- A listing (or nested listing) that misses `Id`, `MakelaarId` or `MakelaarNaam` is ignored.

**A 401 response from Funda is retried, like other temporary errors.**

Funda sends `401 Unauthorized` when too many requests are made, instead of the usual `429 Too Many Requests`. Because of this, the retry policy treats 401 as a temporary error and retries it, on top of the usual temporary errors (network failures, 5xx, 408, 429).

Side effect: a wrong or missing API key also returns 401, so it does not fail right away. The request is retried until all 5 retries are used up (about a minute of waiting), and only then is the failure reported.

# Decisions

A running list of decisions made in this project, with a reason for each.

**Loading listings is all-or-nothing, and a failed reload keeps the previous data.**
- If any page fails to load, ecause of an HTTP error that persists after retries, a response that is not valid JSON, or an empty response the whole load fails and the user has to run `load` again. Listings already read from earlier pages are discarded.
- When data for the same city and feature was loaded before, the new data replaces it only if the new load succeeds. If the new load fails, the previous snapshot stays in use, so the user can keep working with the older data.


**Corrupted data from Funda does not cause data loading or rating construction to fail.**

It has been observed that Funda returns listings containing corrupted or incomplete data. The following cases have been identified:

- Listings without a `MakelaarId` in the root object. Some of these listings contain nested objects, and some of those nested objects may have a `MakelaarId`.
- Listings with child objects where some of the child objects are missing a `MakelaarId`.

The system tries to handle these cases so that valid listings can still be included in the rating process.

The following rules are applied:

- Listings that are null are ignored. 
- Listings with nested objects: The nested objects are treated as separate listings and included in the rating process. The root listing is ignored because it is considered a group of listings rather than an individual listing. Nested listing that misses `MakelaarId` is ignored. 
- A listing without nested objects and without a MakelaarId is ignored.
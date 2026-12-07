# Decisions

A running list of decisions made in this project, with a short reason for each.

- **Loading listings is all-or-nothing, and a failed reload keeps the previous data.**
  - If any page fails to load, because of an HTTP error that persists after retries or corrupted data, the whole load fails and the user has to run `load` again. Listings already read from earlier pages are discarded.
  - A listing that is `null` on a page is skipped. It does not fail the load.
  - When data for the same city and feature was loaded before, the new data replaces it only if the new load succeeds. If the new load fails, the previous snapshot stays in use, so the user can keep working with the older data.

# Data Model: Add Feed Subscriptions

Source of truth for behavior: [spec.md](./spec.md). Wire format:
[contracts/subscriptions.md](./contracts/subscriptions.md).

## Subscription

One address added during the current API process.

| Field | Type | Required | Rule |
|-------|------|----------|------|
| address | string | yes | The submitted text. Preserved character for character when it contains a non-space character. |
| position | order in the list | derived | Not stored as its own field. Index 0 is the oldest. New entries append at the end. |

There is no title, article, id, owner, or timestamp in this phase.

A repeated address is a separate entry. Nothing relates one entry to another.

## SubscriptionStore

Process-wide collection owned by the API.

| Rule | Behavior |
|------|----------|
| Lifetime | Created with the API process. Discarded when that process exits. Not written to disk. |
| Visibility | Every request in that process sees the same collection, so every browser window of that run sees the same rows. |
| Ownership | `SubscriptionStore` is the only type that holds the collection. Route handlers call add and list. |
| Add | If `address` is null, empty, or only whitespace, the collection is unchanged. Otherwise the string is appended as submitted. |
| List | Returns addresses from oldest to newest. |
| Concurrency | Adds and lists are safe for overlapping requests from two windows. Callers still observe a single ordered list. |
| Removal | No remove operation. |

## Lifecycle

1. API start: the collection is empty.
2. Accepted add: one new entry at the end.
3. Rejected add (blank): no transition.
4. Browser window opens or reloads: it reads the current collection. The collection does not change.
5. Browser window closes: the collection does not change.
6. API process stops: the collection is gone.
7. API process starts again: a new empty collection. Entries from the previous process are absent.

## Validation

- Blank and whitespace-only input is ignored.
- The value is not checked as a URL, as a reachable host, or as RSS or Atom.
- There is no maximum length and no uniqueness check.
- The UI shows the address as text. It does not interpret the string as markup.

## Out of scope for this model

Articles, feed documents, folders, read state, users, and any record that
survives a process restart.

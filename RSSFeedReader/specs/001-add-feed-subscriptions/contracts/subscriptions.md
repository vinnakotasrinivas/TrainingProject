# Contract: Subscriptions

Local HTTP API used by the Blazor WebAssembly client. This phase exposes
two operations. It does not fetch the address.

**Base URL**: `http://localhost:5151/api/`

**CORS origins**: `http://localhost:5213`, `https://localhost:7025`

The UI reads the base URL from `ApiBaseUrl`. Components do not hardcode the
host.

## Get subscriptions

`GET /api/subscriptions`

**Response**: `200 OK`

```json
[
  "https://example.com/first.xml",
  "https://example.com/first.xml"
]
```

- JSON array of strings.
- Oldest entry is first.
- An empty collection is `[]`.
- Duplicate addresses appear once per accepted add.

## Add a subscription

`POST /api/subscriptions`

**Request body**:

```json
{
  "address": "https://example.com/feed.xml"
}
```

| `address` | Result |
|-----------|--------|
| A string containing a non-space character | Append that exact string. `200 OK` and the full array, oldest first. |
| Missing, null, `""`, or whitespace only | Collection unchanged. `200 OK` and the current array. No error body. |

Example. After one prior entry, a second add returns both:

```json
[
  "https://example.com/first.xml",
  "not a feed"
]
```

The second value is stored even though it is not a feed.

## Client rules

- The page sends an add only when the field has a non-space character.
- A blank confirmation does not show a message and does not change the list.
- After a successful add, the page shows the returned array immediately.
- A newly opened window calls get and shows that array.
- Address strings are shown as text, in order, with no article fields.

## Not in this contract

No delete, update, authentication, feed fetch, item list, or error catalog.
A stopped API process retains nothing; the next start returns `[]`.

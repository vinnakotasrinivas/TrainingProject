# Research: Add Feed Subscriptions

Phase 0 resolves technical choices for the MVP. Sources are
`StakeholderDocuments/TechStack.md`, `StakeholderDocuments/ProjectGoals.md`,
the feature spec, and the constitution. The installed SDK on this machine
is 11.0.100.

## Runtime

**Decision**: Target `net11.0` for both projects, using the installed
.NET SDK 11.0.100.

**Rationale**: The stakeholder documents require ASP.NET Core and Blazor
WebAssembly and do not pin an older target framework. One SDK version for
the API and the UI avoids a split toolchain. The SDK present for this
workspace is 11.0.100.

**Alternatives considered**: Pinning `net8.0` or `net10.0` for LTS familiarity
was rejected because no document requires an older target and the available
SDK is 11.

## Application shape

**Decision**: Standalone Blazor WebAssembly UI plus a separate ASP.NET Core
Web API. Default origins are `http://localhost:5213` and
`http://localhost:5151`. `ApiBaseUrl` is `http://localhost:5151/api/`.
CORS allows `http://localhost:5213` and `https://localhost:7025` only.

**Rationale**: TechStack.md assigns those projects, ports, the settings file,
and that CORS list. Separate processes are what make a second browser window
share one list and a full API stop clear it.

**Alternatives considered**: A hosted Blazor app on one port was rejected
because it drops the documented CORS and port split. A UI-only list was
rejected because two windows would not share state unless the API owns it.

## Where the list lives

**Decision**: One `SubscriptionStore` registered as a singleton in the API.
It keeps addresses in insertion order. The process exit clears the list.
Opening a second browser window loads the same list through the API. Closing
a window does not call the API. There is no push channel.

**Rationale**: The spec says every window of a run shows the same rows, and
the list is empty only after the application is fully stopped and started
again. A singleton in the API process matches that. The acceptance check
opens a second window; it does not require an already-open window to update
by itself. SignalR or polling would be extra machinery for a behavior the
spec does not demand.

**Alternatives considered**: Browser memory was rejected because each window
would have a private list. A database was rejected because this phase must
not persist. A static list inside an endpoint was rejected because the
constitution requires a dedicated store type.

## Representation

**Decision**: Store each subscription as the address string the user
submitted. The list response is a JSON array of those strings, oldest first.
The add request is a JSON object with a single `address` string. Duplicate
addresses are appended. Values that contain any non-space character are
stored unchanged, including surrounding spaces. Null, empty, and space-only
values are not stored.

**Rationale**: The spec identifies a subscription by the text entered and by
its place in the list. A string is enough. Keeping the request type in the
API and the response as a string array avoids copying a DTO class into the
UI.

**Alternatives considered**: A shared contracts project was deferred until a
named DTO would otherwise be duplicated. An id field was rejected because
nothing in this phase edits or deletes a row. Trimming stored text was
rejected because the row must match what the user entered.

## Feed I/O and packages

**Decision**: Do not reference `System.ServiceModel.Syndication`, and do not
register an `HttpClient` that fetches subscription addresses. The Blazor
host registers one `HttpClient` whose base address is `ApiBaseUrl`, used
only for the subscriptions API.

**Rationale**: Project goals and the constitution forbid feed fetching in
the MVP. TechStack.md still requires the UI to call the API through
configuration. Those are different HTTP uses. The feed parser and a feed
`HttpClient` belong to the Extended-MVP.

**Alternatives considered**: Adding the parser now "so it is ready" was
rejected by the phase-boundary rule.

## Blank input

**Decision**: The page does not send a request when the field is empty or
spaces, and it shows no message. The store ignores the same input if a
request arrives anyway and returns the current list with HTTP 200.

**Rationale**: The spec requires an unchanged list and no error message.
Doing it in the page covers the user path. Doing it in the store keeps a
blank row out of the canonical list.

**Alternatives considered**: HTTP 400 was rejected because an error status
invites an error message this phase does not have.

## Verification

**Decision**: This phase is verified by `dotnet build` and the manual
scenarios in `quickstart.md`. No xUnit project is created now.

**Rationale**: The constitution says automated tests are not required for
the MVP, and TechStack.md lists xUnit under later enhancements.

**Alternatives considered**: A store unit test now would be allowed later
and is useful, but it is not required to finish this phase.

## UI shell

**Decision**: Before the subscriptions page is added, remove template demo
pages (`Home.razor`, `Counter.razor`, `Weather.razor` when present) and
their nav links. `Subscriptions.razor` is the only page with `@page "/"`.
The nav label is "Subscriptions". Addresses are rendered as text, with
wrapping and no truncation.

**Rationale**: TechStack.md treats leftover demo routes as a blocking
startup defect. The spec requires the full address text and no article
markup.

**Alternatives considered**: Keeping the template home page and using another
route was rejected because two pages would own `/`.

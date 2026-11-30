# Implementation Plan: Add Feed Subscriptions

**Branch**: `001-add-feed-subscriptions` | **Date**: 2026-11-22 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-add-feed-subscriptions/spec.md`

## Summary

The MVP lets one person add feed addresses and see them in a list. Addresses
are kept exactly as typed, including duplicates, oldest first. The list is
shared by every browser window of the same run and disappears when the API
process stops.

Technical approach: an ASP.NET Core Web API (`net11.0`) owns a singleton
in-memory store. A Blazor WebAssembly UI on a separate localhost port reads
and updates that store. The UI does not fetch feeds. Details and rejected
options are in [research.md](./research.md).

## Technical Context

**Language/Version**: C# on .NET 11 (`net11.0`), SDK 11.0.100

**Primary Dependencies**: ASP.NET Core Web API; Blazor WebAssembly.
No feed parser, no database provider, no extra NuGet packages for this phase.

**Storage**: In-memory list inside the API process. The list is dropped when
that process exits. Nothing is written to disk.

**Testing**: Manual validation in [quickstart.md](./quickstart.md). Automated
tests are not part of this phase. If they are added later they use xUnit and
cover `SubscriptionStore` without calling the public internet.

**Target Platform**: Local Windows, macOS, and Linux. API default
`http://localhost:5151`. UI default `http://localhost:5213`.

**Project Type**: Web application split into a Web API and a Blazor
WebAssembly client.

**Performance Goals**: One person can add an address and see it in the list
in the same view, with no second refresh step, inside the 30-second
first-use outcome in the spec. The screen shows at least 10 rows in entry
order.

**Constraints**: The subscription address is never used as a request URL.
No XML parsing, no HTML rendering, no sign-in, no delete, no persistence.
Blank or space-only input does not change the list and shows no message.
CORS allows only the configured UI origins.

**Scale/Scope**: One local user, one API process, two browser windows, one
screen. The list holds every address added in that run, with no maximum
length and no uniqueness rule.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Pre-design review against `.specify/memory/constitution.md` v1.0.0. Active
phase: MVP.

| Gate | Result | Evidence |
|------|--------|----------|
| I. Untrusted feed input | Pass | The address is stored and shown as text. This phase does not fetch, parse, or render feed content. The only HTTP calls are from the UI to the local API. |
| II. Phase-bounded delivery | Pass | Scope is add and list. Fetching, validation of feed shape, persistence, delete, polling, and error catalogs are excluded. |
| III. Replaceable module boundaries | Pass | `SubscriptionStore` in the API is the only type that owns the collection. Endpoints call it. The UI is not the canonical store. The wire format is a string, so no DTO is copied into both projects. |
| IV. Explicit local configuration | Pass | API `http://localhost:5151`, UI `http://localhost:5213`, `ApiBaseUrl` `http://localhost:5151/api/`, CORS limited to the UI origins. `AllowAnyOrigin` is not used. |
| V. Clean, buildable changes | Pass | Template demo pages are removed before the feature page. One page owns `/`. `dotnet build` is required. Tests are deferred, which this principle allows for the MVP. |
| Technology and scope | Pass | ASP.NET Core Web API plus Blazor WebAssembly, one local user, plain UI, no accounts. |

No gate failed. Complexity tracking is empty.

### Post-design re-check

Reviewed [data-model.md](./data-model.md), [contracts/subscriptions.md](./contracts/subscriptions.md),
and [quickstart.md](./quickstart.md).

| Gate | Result | Evidence |
|------|--------|----------|
| I. Untrusted feed input | Pass | The contract has no outbound fetch. Responses are address strings. The quickstart never opens a feed. |
| II. Phase-bounded delivery | Pass | The contract exposes get and add only. The data model has no article, folder, or read state. |
| III. Replaceable module boundaries | Pass | The store is the only owner of the list. A later storage replacement swaps that type. The UI contract is get and add. |
| IV. Explicit local configuration | Pass | Quickstart runs the documented ports and checks CORS by using the UI origin. |
| V. Clean, buildable changes | Pass | Quickstart requires a successful build, one root page, and no demo routes. |

Post-design result: pass. No constitution change is required.

## Project Structure

### Documentation (this feature)

```text
specs/001-add-feed-subscriptions/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
│   └── subscriptions.md
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)

```text
RSSFeedReader.sln
backend/RSSFeedReader.Api/
├── Program.cs                          # CORS, singleton store, subscription routes
├── Subscriptions/
│   └── SubscriptionStore.cs            # add and list; the only owner of the collection
├── Properties/
│   └── launchSettings.json             # http://localhost:5151
└── RSSFeedReader.Api.csproj

frontend/RSSFeedReader.UI/
├── Program.cs                          # HttpClient BaseAddress from ApiBaseUrl
├── Pages/
│   └── Subscriptions.razor             # @page "/"; address field, add, text list
├── Layout/
│   └── NavMenu.razor                   # Subscriptions link only
├── wwwroot/
│   └── appsettings.json                # ApiBaseUrl
├── Properties/
│   └── launchSettings.json             # http://localhost:5213
└── RSSFeedReader.UI.csproj
```

**Structure Decision**: Two projects, matching
`StakeholderDocuments/TechStack.md`. The API project is the system of record
for the current run. The Blazor WebAssembly project is a standalone client,
not a hosted Blazor app, because the documents assign separate ports and a
CORS allow-list. No shared class library in this phase: the request and
response bodies are strings, documented once in `contracts/subscriptions.md`.
A shared project is required later only if a named DTO would otherwise be
copied into both sides. No test project in this phase.

## Complexity Tracking

No constitution violations. This section is intentionally empty.

<!--
Sync Impact Report
- Version change: unratified template → 1.0.0
- Modified principles:
  - [PRINCIPLE_1_NAME] → I. Untrusted Feed Input (Security)
  - [PRINCIPLE_2_NAME] → II. Phase-Bounded Delivery (Maintainability)
  - [PRINCIPLE_3_NAME] → III. Replaceable Module Boundaries (Maintainability)
  - [PRINCIPLE_4_NAME] → IV. Explicit Local Configuration (Security and Maintainability)
  - [PRINCIPLE_5_NAME] → V. Clean, Buildable Changes (Code Quality)
- Added sections:
  - Technology and Scope Constraints
  - Quality Gates
- Removed sections: none (template placeholders were replaced in place)
- Follow-up TODOs: none
- Rationale: initial ratification. The prior file held only unresolved
  template tokens, so the first governed version is 1.0.0.
-->

# RSS Feed Reader Constitution

Rules for a local, single-user RSS/Atom reader built with an ASP.NET Core
Web API and a Blazor WebAssembly UI. Security, maintainability, and code
quality are mandatory. Each principle is a check a reviewer can apply to a
change in the active phase: MVP, Extended-MVP, or post-MVP.

## Core Principles

### I. Untrusted Feed Input (Security)

Every subscription URL, and every byte later fetched from a feed, is
untrusted input. The MVP skips URL validation on purpose. That shortcut is
safe only while the app does not fetch or render remote content.

- MVP MUST NOT call the network, parse XML, or render feed HTML. A
  subscription is an opaque string stored and shown as text.
- Extended-MVP fetch MUST use `http` or `https` only, MUST set an explicit
  timeout on `HttpClient`, and MUST show one user-facing failure:
  "Failed to load feed". The response MUST NOT include stack traces,
  internal URLs, or exception text.
- The API MUST NOT follow redirects onto non-HTTP(S) schemes. Redirects that
  stay on `http` or `https` MAY be followed inside the same timeout.
- Item display MUST stay plain text (title and link) until an HTML sanitizer
  is part of the approved stack. Post-MVP rich content MUST pass through
  that sanitizer before any markup is rendered.
- The UI MUST render subscription URLs and item titles as text.

Rationale: outbound fetch and HTML are the real exposure for this app
(user-supplied URLs, remote XML, later markup). Keeping them out of the MVP,
then constraining them when they arrive, is the security bar.

### II. Phase-Bounded Delivery (Maintainability)

A change MUST stay inside the active phase. Implementing a later phase is
out of scope until that phase is the current goal.

- MVP MUST provide only two behaviors: add a subscription by URL, and show
  the subscription list. After a successful add, the list MUST update in the
  same session.
- MVP MUST NOT add feed fetching, parsing, URL validation, persistence,
  delete, polling, read/unread state, folders, or detailed error catalogs.
- Extended-MVP MUST add only manual refresh, item title and link, and the
  basic failure message. It MUST NOT add background polling or a database.
- Post-MVP work (EF Core, `BackgroundService`, OPML, sync, notifications)
  MUST NOT be scaffolded inside MVP or Extended-MVP code.

Rationale: the stakeholder scope is a short proof of concept. Extra surface
area slows delivery and creates security and maintenance work the phase does
not need.

### III. Replaceable Module Boundaries (Maintainability)

The API and the UI MUST stay separate so feed fetching and persistence can
be added without rewriting the client.

- The ASP.NET Core API MUST own the subscription collection and, in
  Extended-MVP, feed fetch and parse via `System.ServiceModel.Syndication`.
- The Blazor WebAssembly UI MUST own the URL field, the add action, the
  list, and (Extended-MVP) refresh plus item display. The UI MUST NOT parse
  feeds and MUST NOT be the canonical store of subscriptions.
- In-memory storage MUST live behind a dedicated type that exposes add and
  list. Endpoints MUST call that type. They MUST NOT own the collection.
- MVP storage MAY be an in-memory list and MAY drop data when the process
  exits. That storage type MUST be the only code that knows the collection
  is a `List`, so a later EF Core + SQLite implementation can replace it.
- If API and UI share a DTO, it MUST live in one shared project. The same
  shape MUST NOT be hand-copied into both sides.

Rationale: the chosen stack is meant to absorb persistence and background
work later. That holds only if the MVP list is not buried in a page or an
endpoint.

### IV. Explicit Local Configuration (Security and Maintainability)

The backend listen URL, the frontend listen URL, `ApiBaseUrl`, and the CORS
allow-list MUST describe the same pair of localhost origins.

- Default API origin is `http://localhost:5151`. Default UI origin is
  `http://localhost:5213`. `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
  MUST set `ApiBaseUrl` to the API origin plus `/api/`. Backend CORS MUST
  allow the UI origin.
- The Blazor host MUST read `ApiBaseUrl` from configuration. A missing value
  MAY fall back to `http://localhost:5151/api/`. Components MUST NOT hardcode
  the API host.
- CORS MUST allow only the configured frontend origins. `AllowAnyOrigin`
  MUST NOT be used.
- This local POC has no secrets. A later connection string or key MUST come
  from configuration or user secrets, and MUST NOT be committed in source.

Rationale: the documented local failure is a UI that cannot reach the API
because launch settings, `appsettings.json`, or CORS drifted. An open CORS
policy is the matching security failure.

### V. Clean, Buildable Changes (Code Quality)

Each change MUST leave the solution buildable and limited to the behavior
the active phase requires.

- Before any feature page is added, the Blazor template demos
  (`Home.razor`, `Counter.razor`, `Weather.razor`) and their nav links MUST
  be removed. Exactly one page MUST own `@page "/"`.
- A change MUST compile with `dotnet build` for every project it touches.
  An ambiguous-route exception is a defect and MUST be fixed before more UI
  work.
- MVP public API operations MUST be add-subscription and get-subscriptions.
  Type and route names MUST state that behavior, for example
  `Subscriptions`.
- A type or Razor component MUST have one job. A component MAY both call the
  API and render the list in the MVP. It MUST NOT also parse feeds or format
  HTML.
- Unused template assets and commented-out experiments MUST NOT be merged.
- Automated tests are not required for the MVP. When tests are added they
  MUST use xUnit, MUST cover the storage boundary, and in Extended-MVP MUST
  cover parse-and-map of a fixture feed. Tests MUST NOT call the public
  internet; use a local fixture or a stub `HttpMessageHandler`.

Rationale: quality means a reviewer can see the phase behavior in a small
diff, the app builds, and routes do not collide. Tests are a later gate with
a fixed tool and a fixed boundary, which matches the post-MVP plan.

## Technology and Scope Constraints

- Backend MUST be an ASP.NET Core Web API. Frontend MUST be Blazor
  WebAssembly. Both MUST run on Windows, macOS, and Linux with the repo's
  .NET SDK.
- Feed parsing, when the Extended-MVP adds it, MUST use
  `System.ServiceModel.Syndication` and MUST target ordinary RSS and Atom.
- Extended-MVP manual checks MUST include
  `https://devblogs.microsoft.com/dotnet/feed/` as the known-good feed.
- The product is one local user. Authentication, accounts, and multi-device
  sync MUST NOT be added unless a later amendment expands scope.
- The UI MUST stay functional and plain. Visual polish, native mobile apps,
  and third-party integrations are outside the current scope.

## Quality Gates

A change is done only when all of the following hold:

- The diff stays inside the active phase (Principle II).
- Principle I holds for that phase: no fetch in the MVP; timeout, scheme
  limits, and the generic failure message in the Extended-MVP.
- API and UI still meet Principle III, and ports, `ApiBaseUrl`, and CORS
  still meet Principle IV.
- `dotnet build` succeeds for every project the change touches.
- For a UI change, the frontend loads and an added URL appears in the
  subscription list. For an Extended-MVP change, refresh of the known-good
  feed shows titles and links, and a failed fetch shows only
  "Failed to load feed".
- Template demo pages are absent, and exactly one page uses `@page "/"`.

A reviewer MUST reject a change that adds a deferred feature, opens CORS to
any origin, renders unsanitized feed HTML, or hardcodes the API URL in a
component.

## Governance

This constitution is the source of truth for how the RSS Feed Reader is
built. `StakeholderDocuments/ProjectGoals.md`, `AppFeatures.md`, and
`TechStack.md` describe product scope. On engineering rules, this
constitution wins. On product scope, those documents win, and this
constitution MUST be amended in the same change so the two agree.

Amendments:

- A change to principles, constraints, or gates MUST update this file in the
  same change that relies on the new rule.
- Versions follow semantic versioning:
  - MAJOR: a principle is removed or redefined so earlier guidance no longer
    applies.
  - MINOR: a principle or section is added, or guidance is materially
    expanded.
  - PATCH: wording, clarification, or a typo.
- `Last Amended` MUST be the date of the change, ISO `YYYY-MM-DD`.
  `Ratified` stays the original adoption date.
- The Sync Impact Report comment at the top is review scratch. It MUST be
  removed before this file is committed.

Compliance:

- Specs, plans, and task lists MUST be checked against these principles
  before implementation starts.
- A pull request MUST name its phase (MVP, Extended-MVP, or post-MVP) and
  MUST keep later-phase work out of an earlier phase.
- A database, a background worker, or a second client MUST be justified in
  the change description against the active phase, or the change MUST be
  rejected.

**Version**: 1.0.0 | **Ratified**: 2026-11-22 | **Last Amended**: 2026-11-22

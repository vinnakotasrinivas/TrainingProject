# Tasks: Add Feed Subscriptions

**Input**: Design documents from `/specs/001-add-feed-subscriptions/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Automated tests are not part of this phase. The spec and constitution leave them for later work. Validate with quickstart.md.

**Organization**: Tasks are grouped by user story so each story can be implemented and checked on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Solution**: `RSSFeedReader.sln` at the repository root
- **API**: `backend/RSSFeedReader.Api/`
- **UI**: `frontend/RSSFeedReader.UI/`
- **Feature docs**: `specs/001-add-feed-subscriptions/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the solution and the two projects from plan.md

- [X] T001 Create the empty solution file `RSSFeedReader.sln` at the repository root
- [X] T002 [P] Create the ASP.NET Core Web API project targeting `net11.0` at `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [X] T003 [P] Create the Blazor WebAssembly project targeting `net11.0` at `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [X] T004 Add `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` to `RSSFeedReader.sln`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Ports, API base URL, CORS, and template cleanup that every story uses

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [X] T005 [P] Set the API listen URL to `http://localhost:5151` in `backend/RSSFeedReader.Api/Properties/launchSettings.json`
- [X] T006 [P] Set the UI listen URL to `http://localhost:5213` in `frontend/RSSFeedReader.UI/Properties/launchSettings.json`
- [X] T007 [P] Set `ApiBaseUrl` to `http://localhost:5151/api/` in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [X] T008 [P] Register one `HttpClient` in `frontend/RSSFeedReader.UI/Program.cs` whose base address comes from `ApiBaseUrl`, falling back to `http://localhost:5151/api/`
- [X] T009 [P] Remove template demo pages `frontend/RSSFeedReader.UI/Pages/Home.razor`, `frontend/RSSFeedReader.UI/Pages/Counter.razor`, and `frontend/RSSFeedReader.UI/Pages/Weather.razor` when present, and remove their links from `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, leaving no `@page "/"`
- [X] T010 [P] Remove the template weather sample from `backend/RSSFeedReader.Api/Program.cs` and any sample model file the Web API template added under `backend/RSSFeedReader.Api/`
- [X] T011 Add a CORS policy in `backend/RSSFeedReader.Api/Program.cs` that allows only `http://localhost:5213` and `https://localhost:7025`

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Add a feed address and see it (Priority: P1) 🎯 MVP

**Goal**: Add one address and show that exact text immediately, with no articles, sign-in, or edit controls

**Independent Test**: Open the UI, add one feed address, and confirm that exact text is the only row and that no article from the feed is shown

### Implementation for User Story 1

- [X] T012 [P] [US1] Implement add and list in `backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs` for data-model.md `Subscription.address`
- [X] T013 [P] [US1] Add `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` with `@page "/"` so one confirmation sends `address` and renders each returned string as plain text
- [X] T014 [P] [US1] Add a single Subscriptions link to `/` in `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`
- [X] T015 [US1] Register `SubscriptionStore` as a singleton and map `GET /api/subscriptions` and `POST /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs` per `specs/001-add-feed-subscriptions/contracts/subscriptions.md`

**Checkpoint**: User Story 1 is functional and can be checked on its own

---

## Phase 4: User Story 2 - Review every address added this run (Priority: P2)

**Goal**: Show every address from this run, oldest first, including duplicates, in every window of the running API

**Independent Test**: Add three addresses, including one repeat, and confirm three rows in entry order. Open a second window and confirm it shows those same rows. Close that window and confirm the first window is unchanged

### Implementation for User Story 2

- [X] T016 [US2] Return the collection oldest-first from `backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs` per data-model.md `Subscription.position`
- [X] T017 [US2] Load `GET /api/subscriptions` when `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` opens and render one plain-text row per returned string in that order

**Checkpoint**: User Stories 1 and 2 both work. A second window shows the shared list

---

## Phase 5: User Story 3 - Start over with an empty list (Priority: P3)

**Goal**: A full stop of the API drops the list. Closing a browser window does not

**Independent Test**: Add at least one address, stop the API process, start it again, reload the UI, and confirm the list has no rows

### Implementation for User Story 3

- [X] T018 [P] [US3] Keep the collection inside the API process only, in `backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs`, matching the store lifetime in data-model.md
- [X] T019 [P] [US3] Read the list only from `GET /api/subscriptions` in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`, with no browser-persisted copy of the addresses

**Checkpoint**: All three stories are functional. Restarting the API yields an empty list

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Confirm the phase boundary and run the manual validation

- [X] T020 [P] Confirm `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor` is the only file under `frontend/RSSFeedReader.UI/` that contains `@page "/"`
- [X] T021 [P] Confirm `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` has no feed-parser package and `backend/RSSFeedReader.Api/Program.cs` does not fetch subscription addresses
- [X] T022 [P] Confirm the only `HttpClient` registration is the API client in `frontend/RSSFeedReader.UI/Program.cs`
- [X] T023 Run `dotnet build RSSFeedReader.sln` and the manual scenarios in `specs/001-add-feed-subscriptions/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
- **Polish (Phase 6)**: Depends on the user stories selected for the increment

### User Story Dependencies

- **User Story 1 (P1)**: Starts after Foundational. No dependency on other stories
- **User Story 2 (P2)**: Starts after User Story 1. It extends `SubscriptionStore.cs` and `Subscriptions.razor`
- **User Story 3 (P3)**: Starts after User Story 1. It checks the same store and page and does not require User Story 2's multi-row rendering

### Within Each User Story

- No test tasks in this phase
- `SubscriptionStore` before the routes that use it (T012 before T015)
- Story complete before the next story that edits the same files

### Parallel Opportunities

- T002 and T003 can run together after T001
- T005, T006, T007, T008, T009, and T010 can run together after Setup
- T011 follows T010 because both edit `backend/RSSFeedReader.Api/Program.cs`
- T012, T013, and T014 can run together; T015 follows T012
- T018 and T019 can run together after User Story 1
- T020, T021, and T022 can run together before T023

---

## Parallel Example: User Story 1

```text
T012 Implement SubscriptionStore in backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs
T013 Add frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
T014 Add the Subscriptions link in frontend/RSSFeedReader.UI/Layout/NavMenu.razor
```

Then, after T012:

```text
T015 Map GET and POST /api/subscriptions in backend/RSSFeedReader.Api/Program.cs
```

## Parallel Example: User Story 2

T016 and T017 edit different files, but T017 is checked against the ordered list from T016. Run T016 first, then T017.

## Parallel Example: User Story 3

```text
T018 Keep the collection process-only in backend/RSSFeedReader.Api/Subscriptions/SubscriptionStore.cs
T019 Read addresses only from GET in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Add one address in the UI and confirm the exact text appears with no article content
5. Demo that increment before starting the later stories

### Incremental Delivery

1. Setup + Foundational → projects run and the template samples are gone
2. User Story 1 → one address can be added and seen
3. User Story 2 → the full ordered list, including duplicates, shows in a second window
4. User Story 3 → stopping the API clears the list
5. Polish → `dotnet build` and `quickstart.md`

### Parallel Team Strategy

1. Complete Setup and Foundational together
2. After that, one person can build User Story 1 from T012, T013, and T014 in parallel
3. User Story 2 and User Story 3 wait until User Story 1 has created the store and the page, because they change those same files

---

## Notes

- [P] tasks = different files, no dependencies on incomplete tasks
- [US1], [US2], and [US3] map to the three stories in spec.md
- Automated tests are out of scope for this phase
- Field rules for `Subscription.address` and `Subscription.position` stay in data-model.md; the tasks cite that file instead of copying the rules
- Stop at a checkpoint to validate that story before continuing

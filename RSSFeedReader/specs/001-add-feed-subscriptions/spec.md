# Feature Specification: Add Feed Subscriptions

**Feature Branch**: `001-add-feed-subscriptions`

**Created**: 2026-11-22

**Status**: Draft

**Input**: User description: "MVP RSS reader: a simple RSS/Atom feed reader that demonstrates the most basic capability (add subscriptions) without the complexity of a production-ready application."

## Clarifications

### Session 2026-11-22

- Q: If the application is already running and the user opens a second window, do both windows show the same subscription list? → A: Both windows of the same running application show the same list. The list is empty only after the application is fully stopped and started again.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Add a feed address and see it (Priority: P1)

A person opens the application, pastes a feed address, and confirms the add.
That address appears on the subscription list immediately. The screen shows
the address they typed and does not show articles from the feed.

**Why this priority**: This is the demonstration. Without adding an address
and seeing it listed, the application has no user-visible behavior.

**Independent Test**: Open the application, enter one feed address, add it,
and confirm that exact address is the only row on the list and that no
article from the feed is shown.

**Acceptance Scenarios**:

1. **Given** the application is open and no subscriptions have been added,
   **When** the user enters a feed address and adds it,
   **Then** that address appears on the list right away.
2. **Given** the user has just added an address,
   **When** they look at the list,
   **Then** the row shows the address text exactly as entered, and no
   article title, summary, or article link from that feed is shown.
3. **Given** the application is open,
   **When** the user has not signed in,
   **Then** they can still add an address. There is no sign-in step.
4. **Given** an address is on the list,
   **When** the user looks for a way to remove or change it,
   **Then** no remove or edit control is offered.

---

### User Story 2 - Review every address added this run (Priority: P2)

A person adds several feed addresses in one sitting and uses the list as a
record of what they added. Earlier entries stay visible. A repeated address
is kept as its own entry. Nothing on the list is a story from a feed.

**Why this priority**: A one-row demo is not yet a subscription list. The
list has to hold every address from the current run, in the order entered.

**Independent Test**: Add three addresses, including one repeat, and confirm
the list shows three rows, in entry order, matching the text that was typed.
Open a second window of the same running application and confirm it shows
those same three rows.

**Acceptance Scenarios**:

1. **Given** one address is already on the list,
   **When** the user adds a different address,
   **Then** both rows are visible, with the earlier address above the newer one.
2. **Given** an address is already on the list,
   **When** the user adds that same address again,
   **Then** a new row appears and the earlier row remains.
3. **Given** the user has added several addresses and the application is
   still running,
   **When** they open a second window,
   **Then** that window shows the same rows in the same order.
4. **Given** two windows show the same list,
   **When** the user closes one window and the application keeps running,
   **Then** the remaining window still shows the same rows.

---

### User Story 3 - Start over with an empty list (Priority: P3)

A person fully stops the application and starts it again. The subscription
list is empty. Addresses from the previous run are gone. Closing a window
while the application keeps running does not clear the list. This version
does not keep a saved list.

**Why this priority**: The demonstration is intentionally temporary. Users
and reviewers need to know that a full stop clears the list, so a missing
list after a new start is expected.

**Independent Test**: Add at least one address, fully stop the application,
start it again, and confirm the list has no rows.

**Acceptance Scenarios**:

1. **Given** the user added one or more addresses,
   **When** they fully stop the application and start it again,
   **Then** the list is empty.
2. **Given** a new run with nothing added yet,
   **When** the user views the list,
   **Then** no subscriptions are shown.

---

### Edge Cases

- The user tries to add a blank entry (nothing typed, or only spaces). The
  list does not change, and the application shows no error message.
- The user submits text that is not a feed address, such as ordinary words
  or a normal website address. The text is added and shown as entered. There
  is no error message and no article list.
- The user submits a very long address. The list shows the full text that
  was entered.
- The user opens a second window while the application is still running.
  That window shows the same addresses as the first. Closing one window
  leaves the list in the other.
- The user fully stops the application and starts it again. The new run
  starts with an empty list and does not show addresses from the earlier run.
- The user expects articles, a delete control, or a saved list after
  restart. None of those are available in this version.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The user MUST be able to type or paste a feed address and add
  it with a single confirmation.
- **FR-002**: After a successful add, the new address MUST appear on the
  subscription list immediately, without a separate refresh action.
- **FR-003**: The list MUST show every address added during the current run
  of the application.
- **FR-004**: Each row MUST show the address text exactly as the user entered
  it. The application MUST NOT replace it with a feed title or other name.
- **FR-005**: The application MUST NOT contact a feed and MUST NOT display
  articles, headlines, summaries, or other content from a feed.
- **FR-006**: The application MUST NOT check that an address is a well-formed
  link, a reachable site, or a real RSS or Atom feed. Any entry that contains
  non-space text MUST be stored and shown as entered.
- **FR-007**: Subscriptions MUST last for the current run and MUST be shared
  by every window of that run. Closing a window while the application keeps
  running MUST leave the list intact. After the application is fully stopped
  and started again, the list MUST be empty.
- **FR-008**: A separately started run MUST have its own list. It MUST show
  only addresses added during that run.
- **FR-009**: The user MUST be able to use the application with no account
  and no sign-in.
- **FR-010**: The application MUST NOT provide delete, edit, rename, folders,
  read or unread marks, import, export, or automatic updates in this version.
- **FR-011**: Submitting an empty or space-only entry MUST leave the list
  unchanged and MUST NOT show an error message.
- **FR-012**: Submitting an address that is already on the list MUST add
  another row. Both rows MUST remain visible.
- **FR-013**: Rows MUST appear in the order they were added, oldest first.

### Key Entities

- **Subscription**: One address the user added during a run. It has the
  address text as entered and a place in the list based on when it was added.
  Every window of that run shows the same subscriptions. They last until the
  application is fully stopped. A new start has none of them, and they have
  no articles.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A first-time user can add one feed address and see it on the
  list in under 30 seconds, without help beyond what is on the screen.
- **SC-002**: In one run, all of 10 submitted addresses are visible, in the
  order entered, and each row matches the text the user entered.
- **SC-003**: Those 10 rows show no article titles and no article links.
  The count of feed articles on screen is zero.
- **SC-004**: After the application is fully stopped and started again, the
  number of subscriptions carried over from the previous run is zero.
- **SC-005**: Submitting an address that is not a working feed still adds a
  visible row and produces no error message, in the same way as a real feed
  address.
- **SC-006**: With 10 addresses on the list, a second window opened during
  the same run shows all 10 in the same order. Closing that second window
  leaves the first window showing those same 10 addresses.

## Assumptions

- The audience is one person demonstrating subscription management on the
  computer where the application is running. There is no sign-in. Windows of
  the same run share one list. A different run does not share that list.
- A current run starts when the application is started and ends when it is
  fully stopped. Opening another window does not start a new run and does
  not clear the list. Starting the application again after a full stop
  begins a new empty list.
- The user is expected to paste a feed address. The application keeps the
  text as typed and does not interpret it. Checking feed format or
  reachability is out of scope.
- An empty or space-only submission is not a subscription. Ignoring it
  without a message is a choice so the list is not filled with blank rows.
  It is not a feed-validity check.
- The same address may be added more than once and appears as separate rows.
- New rows are added at the bottom. The oldest entry stays at the top.
- The screen stays plain: an entry field, a way to add, and a simple list of
  addresses. Visual polish is out of scope.
- No network connection is required for this version, because feeds are not
  read.
- Later work is out of scope for this specification: reading feeds, showing
  articles, keeping subscriptions after restart, removing a subscription,
  automatic refresh, folders, read and unread state, and moving
  subscriptions between devices.

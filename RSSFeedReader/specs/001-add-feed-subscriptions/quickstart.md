# Quickstart: Add Feed Subscriptions

Manual check that the MVP matches [spec.md](./spec.md). Request and response
shapes are in [contracts/subscriptions.md](./contracts/subscriptions.md).
Stored fields are in [data-model.md](./data-model.md).

## Prerequisites

- .NET SDK 11.0.100 (target `net11.0`)
- Both projects build:

```powershell
dotnet build RSSFeedReader.sln
```

- `backend/RSSFeedReader.Api` listens on `http://localhost:5151`
- `frontend/RSSFeedReader.UI` listens on `http://localhost:5213`
- `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` contains
  `http://localhost:5151/api/`
- API CORS allows `http://localhost:5213` and `https://localhost:7025`
- Demo pages `Home.razor`, `Counter.razor`, and `Weather.razor` are absent
  when the template created them
- Only `Pages/Subscriptions.razor` uses `@page "/"`

## Run

Start the API, then the UI, in two terminals:

```powershell
dotnet run --project backend/RSSFeedReader.Api
```

```powershell
dotnet run --project frontend/RSSFeedReader.UI
```

Open `http://localhost:5213`. The page shows an address field, one way to
add, and a list. No sign-in is shown.

## API checks

With the API running:

1. `GET http://localhost:5151/api/subscriptions` returns `[]`.
2. `POST http://localhost:5151/api/subscriptions` with
   `{ "address": "https://example.com/first.xml" }` returns a one-element
   array containing that exact string.
3. Post `{ "address": "   " }`. The array is unchanged. The response is
   still `200` and has no error message.
4. Post `{ "address": "not a feed" }`, then post the first address again.
   The array has three strings, in that order, including the duplicate.
5. `GET` returns the same three strings. No article titles are present.

## UI checks

Use `http://localhost:5213`.

1. Add `https://example.com/first.xml`. That exact text appears in the list
   without another refresh control. No article title or article link appears.
2. Confirm an empty field and a field of spaces. The list does not change
   and no message appears.
3. Add `not a feed`, then add the first address again. The list shows three
   rows, oldest at the top, text unchanged.
4. Open a second browser window to the same UI origin. It shows the same
   three rows. Close the second window. The first window still shows them.
5. Confirm the page has no remove, edit, folder, or refresh-feed control.

## Restart check

1. Stop the API process. Stopping only a browser window does not count.
2. Start the API again.
3. Reload the UI. The list is empty.
4. `GET http://localhost:5151/api/subscriptions` returns `[]`.

## Done when

- Build succeeds.
- The five UI checks and the restart check match the expected results.
- Ten addresses can be added in one run and seen, in order, in a second
  window (spec outcomes SC-002 and SC-006).

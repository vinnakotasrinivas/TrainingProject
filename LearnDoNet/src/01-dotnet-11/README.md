# 01 — C# 15 on .NET 11

The language tour for this repo. The Orders API in `src/02-minimal-api` calls this library. The repo root README is the map of folders 01–05.

The projects target **.NET 11** (`net11.0`). That target selects **C# 15**. `global.json` pins SDK `11.0.100` and allows a newer 11.0.x patch.

## Run it

From the repo root:

```powershell
dotnet run --project src/01-dotnet-11/DotNet11.App
dotnet test src/01-dotnet-11/DotNet11.Tests
dotnet run src/01-dotnet-11/file-based/Hello.cs
```

The second command runs this folder's xUnit project. The last command compiles one `.cs` file. Leave off `--project` there: that flag expects a `.csproj`. A service still uses a project file; the single file shows what the SDK does before a solution exists.

## What you are looking at

Three projects:

- `DotNet11.Core` is a class library. It has no `Main`. Other projects reference it.
- `DotNet11.App` is a console app. `Program.cs` is the tour. It references the library.
- `DotNet11.Tests` references the library and checks `Place` and order status text.

Each `.csproj` contains:

```xml
<TargetFramework>net11.0</TargetFramework>
<Nullable>enable</Nullable>
<ImplicitUsings>enable</ImplicitUsings>
```

`net11.0` selects the .NET 11 runtime and C# 15. You do not set a language version. Nullable reference types are on: a `string` is not null unless you write `string?`.

.NET 11 is a standard-term release (two years). .NET 10 is the current long-term support release. Same servicing rules; different support length.

## Read in this order

1. `DotNet11.App/Program.cs` — the tour, top to bottom.
2. `DotNet11.Core/Orders/OrderPlacement.cs` — a union for success or a known error.
3. `DotNet11.Core/Orders/OrderStatus.cs` — a closed set of states.
4. `DotNet11.Core/Platform/Dashboard.cs` — sequential `await` versus `Task.WhenAll`.
5. `DotNet11.Core/Platform/Catalog.cs` — `with(...)` inside a collection expression.
6. `DotNet11.Core/Platform/SequenceIndexer.cs` — an indexer added to a type you do not own.
7. `DotNet11.Core/Platform/WarehouseSearch.cs` — `continue aisles` and `break aisles`.

## Ideas this lesson is drilling

**Project model.** A solution is a list of projects. A project compiles to an assembly (a `.dll`, or an `.exe` when `OutputType` is `Exe`). A project reference is how one assembly calls another. That is the shape of a backend repo: domain library, web app, test project.

**Records.** `Order` is a `record`. Two orders with the same id, SKU, and quantity compare equal. Use records for request and response data.

**Nullable references.** `TryGetValue` gives you a `string?`. The lookup in `Program.cs` turns a missing key into text instead of throwing.

**Unions.** `OrderResult` is either an `Order` or an `OrderError`. The `switch` in `Describe` has no discard arm. Add a case to the union and the compiler reports every switch you forgot. Use this for expected failures (validation). Let exceptions signal bugs and broken infrastructure.

**Closed hierarchies.** `OrderStatus` is `closed`, so every direct subclass is in this assembly. `Describe` handles each one and does not need `_ =>`. Use this when you own the set of states (draft, submitted, shipped, cancelled).

**Async.** `LoadSequentialAsync` waits for orders, then for stock. `LoadConcurrentAsync` starts both and waits once. The printed times should show the overlap (about 400 ms versus about 200 ms). Pass a `CancellationToken` on I/O methods so a request can stop work when the client disconnects.

**Collection expressions.** `[with(StringComparer.OrdinalIgnoreCase), ..emails]` builds a `HashSet<string>` and passes the comparer to the constructor. `"Ada@Example.com"` and `"ada@example.com"` are one entry.

## Exercises

Do these in the existing files, then run `dotnet test src/01-dotnet-11/DotNet11.Tests` and `dotnet run --project src/01-dotnet-11/DotNet11.App` from the repo root.

1. Add `public sealed record class Backordered(int Days) : OrderStatus;` and build. Fix the switch the compiler flags.
2. Add a third union case, `public readonly record struct OrderWarning(string Message);`, by changing the union to `public union OrderResult(Order, OrderError, OrderWarning);`. Update `Describe` and add a test.
3. In `Catalog.NormalizeEmails`, remove `StringComparer.OrdinalIgnoreCase`, run the app, and compare the unique count.

## Leave these for later

C# 15 also has a memory-safety preview (`LangVersion` `preview`). It changes `unsafe` rules. Skip it until you are writing interop.

Library additions in .NET 11 that a later API lesson can use: `System.Text.Json` support for unions, `FullJoin` in LINQ, Zstandard compression, and async validation attributes.

The same ideas without `union` and `closed` are in `src/03-dotnet-10` (C# 14), `src/04-dotnet-9` (C# 13), and `src/05-dotnet-8` (C# 12).

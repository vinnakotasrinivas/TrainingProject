# 06 — C# 11 on .NET 7

Folder 06 in the map at the repo root. This is the language tour for the release before .NET 8. C# 12 is in `src/05-dotnet-8`. C# 10 is in `src/07-dotnet-6`.

The projects target **.NET 7** (`net7.0`). That target selects **C# 11**. The SDK installed here is 11.0.100, which can compile `net7.0` when the .NET 7 targeting pack is present. The process runs on the .NET 7 shared framework. `global.json` still pins SDK 11.0.100.

## Run it

From the repo root:

```powershell
dotnet run --project src/06-dotnet-7/DotNet7.App
dotnet test src/06-dotnet-7/DotNet7.Tests
dotnet run src/06-dotnet-7/file-based/Hello.cs
```

The runtime line should start with `7.0`. Leave `--project` off the last command. `Hello.cs` sets `TargetFramework=net7.0` and `PublishAot=false`. When `dotnet --list-runtimes` has no `7.0` entry, install the .NET 7 runtime, or set `TargetFramework` to a runtime you have, such as `net11.0`, in the three project files and in `Hello.cs`. The root README section "Missing an older runtime" has the steps. The first printed line then shows that newer version.

## Read in this order

1. `DotNet7.App/Program.cs` — the tour, top to bottom.
2. `DotNet7.Core/Language/SkuNote.cs` — a raw string literal.
3. `DotNet7.Core/Language/Shipment.cs` — `required` members.
4. `DotNet7.Core/Language/Route.cs` — list patterns.
5. `DotNet7.Core/Language/SkuText.cs` — a `file` local type.
6. `DotNet7.Core/Language/Labels.cs` — a UTF-8 string literal.

## What C# 11 adds

**Raw string literals.** `$"""` starts a string that keeps its line breaks. `{sku}` is still an interpolation. The closing `"""` chooses how much leading whitespace to strip.

**`required`.** A property marked `required` must be set in the object initializer. `new Shipment()` does not compile until `TrackingNumber` and `Quantity` are assigned. `init` means the value is set at creation and not changed later.

**List patterns.** A `switch` can match the shape of an array. `[]` is empty. `[string only]` is one element. `[string first, .., string last]` takes the first and the last and ignores the middle.

**`file` types.** `file static class SkuNormalizer` exists only in `SkuText.cs`. Another file in the same project cannot name it. Use this for a helper that should not become part of the library's public surface.

**UTF-8 literals.** `"WID-1"u8` is a `ReadOnlySpan<byte>`. The text is stored as UTF-8 bytes. It is not a `string`, so it does not allocate one when you only need the bytes.

## Where the other features live

C# 10, selected by `net6.0`, adds file-scoped namespaces, record structs, and `CallerArgumentExpression`. Those are in `src/07-dotnet-6`.

C# 12, selected by `net8.0`, adds primary constructors, collection expressions, and inline arrays. Those are in `src/05-dotnet-8`.

## Exercises

1. Delete `Quantity = 1` from the `Shipment` initializer in `Program.cs` and build. Read the error, then put the line back.
2. Add a list-pattern arm for exactly two elements and return them joined by `+`. Add a test.
3. In `SkuNote.Format`, add a third line, `Status: submitted`, and update the test.

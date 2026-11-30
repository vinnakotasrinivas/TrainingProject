# 04 — C# 13 on .NET 9

Folder 04 in the map at the repo root. This is the language tour for the release before .NET 10. C# 14 is in `src/03-dotnet-10`. C# 15 is in `src/01-dotnet-11`.

The projects target **.NET 9** (`net9.0`). That target selects **C# 13**. The SDK installed here is 11.0.100, which can compile `net9.0` when the .NET 9 targeting pack is present. The process runs on the .NET 9 shared framework. `global.json` still pins SDK 11.0.100.

## Run it

From the repo root:

```powershell
dotnet run --project src/04-dotnet-9/DotNet9.App
dotnet test src/04-dotnet-9/DotNet9.Tests
dotnet run src/04-dotnet-9/file-based/Hello.cs
```

The runtime line should start with `9.0`. Leave `--project` off the last command. The first line of `Hello.cs` sets `TargetFramework=net9.0`.

## Read in this order

1. `DotNet9.App/Program.cs` — the tour, top to bottom.
2. `DotNet9.Core/Language/SkuList.cs` — `params` on a span.
3. `DotNet9.Core/Language/Escapes.cs` — the `\e` escape.
4. `DotNet9.Core/Language/OrderCounter.cs` — `System.Threading.Lock`.
5. `DotNet9.Core/Language/OrderLabel.cs` — a partial property.
6. `DotNet9.Core/Language/RecentSkus.cs` — `^` inside an object initializer.
7. `DotNet9.Core/Language/SkuSlice.cs` — a `ref struct` passed to a generic method.

## What C# 13 adds

**`params` collections.** `params` used to require an array. It can now be a `ReadOnlySpan<T>`, a `List<T>`, or another collection type. `SkuList.Join("WID-1", "WID-2")` passes a span.

**`\e`.** The escape character is `'\e'`. That is the same value as `'\u001b'`.

**`Lock`.** `lock` on a `System.Threading.Lock` uses that type's scope API. Use one `Lock` per protected region. Do not lock on `this` or on a string.

**Partial properties.** One part of a `partial class` declares the property. Another part supplies `get` and `set`. The parts can be split across files, which is how generators and hand-written code share a type.

**Index from the end.** In an object initializer, `[^1]` means the last element. `RecentSkus.WithLast` writes the last slot and leaves the earlier slots empty.

**`ref struct` and generics.** A `ref struct` can implement an interface, and a generic method can accept it when the constraint says `allows ref struct`. The value is not boxed. A `ref struct` still cannot be stored in a field of a normal class.

## Where the later features live

C# 14, selected by `net10.0`, adds `field`, extension blocks, null-conditional assignment, and `nameof` of an unbound generic. Those are in `src/03-dotnet-10`.

C# 15, selected by `net11.0`, adds `union` and `closed`. Those are in `src/01-dotnet-11`.

## Exercises

1. Call `SkuList.Join()` with no arguments and print the result.
2. In `RecentSkus.WithLast`, also set `[^2]`. Update the test.
3. Move the second `partial class OrderLabel` into a new file. The project should still build.

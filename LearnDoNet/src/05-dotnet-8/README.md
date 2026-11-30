# 05 — C# 12 on .NET 8

Folder 05 in the map at the repo root. This is the language tour for the release before .NET 9. C# 11 is in `src/06-dotnet-7`. C# 10 is in `src/07-dotnet-6`. C# 13 is in `src/04-dotnet-9`. C# 14 is in `src/03-dotnet-10`. C# 15 is in `src/01-dotnet-11`.

The projects target **.NET 8** (`net8.0`). That target selects **C# 12**. .NET 8 is a long-term support release. The SDK installed here is 11.0.100, which can compile `net8.0` when the .NET 8 targeting pack is present. The process runs on the .NET 8 shared framework. `global.json` still pins SDK 11.0.100.

## Run it

From the repo root:

```powershell
dotnet run --project src/05-dotnet-8/DotNet8.App
dotnet test src/05-dotnet-8/DotNet8.Tests
dotnet run src/05-dotnet-8/file-based/Hello.cs
```

The runtime line should start with `8.0`. Leave `--project` off the last command. The first line of `Hello.cs` sets `TargetFramework=net8.0`.

## Read in this order

1. `DotNet8.App/Program.cs` — the tour, top to bottom.
2. `DotNet8.Core/Language/PlacedOrder.cs` — a primary constructor.
3. `DotNet8.Core/Language/SkuBatch.cs` — a collection expression.
4. `DotNet8.Core/Language/QuantityRules.cs` — a lambda with a default parameter.
5. `DotNet8.Core/Language/CountedSkus.cs` — a `using` alias for a tuple.
6. `DotNet8.Core/Language/PriceList.cs` — a `ref readonly` parameter.
7. `DotNet8.Core/Language/SkuSlots.cs` — an inline array.

## What C# 12 adds

**Primary constructors.** A class can take parameters in the same place a record can. `PlacedOrder` trims `sku` while initializing `Sku`. Use the parameters to initialize members. Do not capture them from instance methods unless you mean to keep those values alive.

**Collection expressions.** `[..existing, sku]` builds a new array. `..` spreads the existing items. The same form works for `List<T>` and other collection types.

**Lambda default parameters.** `(int quantity, int minimum = 1) => ...` can be called with one argument. The delegate type needs the same default, or the compiler has nowhere to store it.

**Alias any type.** `using CountedSku = (string Sku, int Quantity);` gives a tuple a name in that file. The alias is not a new runtime type.

**`ref readonly`.** A large struct can be passed without a copy. The method cannot assign to the parameter. The caller writes `in left`.

**Inline arrays.** `[InlineArray(3)]` on a struct makes `slots[0]`, `slots[1]`, and `slots[2]` use storage inside the struct. There is no separate array object.

## Where the later features live

C# 13, selected by `net9.0`, adds `params` collections, `\e`, `Lock`, partial properties, and `allows ref struct`. Those are in `src/04-dotnet-9`.

C# 14, selected by `net10.0`, adds `field`, extension blocks, null-conditional assignment, and `nameof` of an unbound generic. Those are in `src/03-dotnet-10`.

C# 15, selected by `net11.0`, adds `union` and `closed`. Those are in `src/01-dotnet-11`.

## Exercises

1. Give `PlacedOrder` a third primary-constructor parameter, `string customer`, and store it on a property.
2. Change `SkuBatch.Append` so it spreads two arrays. Add a test.
3. Call `QuantityRules.AtLeast` with the minimum omitted and with the minimum set to `3`.

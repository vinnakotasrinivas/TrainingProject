# Learn .NET

Five folders under `src` cover .NET 8 through .NET 11. Two more cover the C# that arrived before .NET 8. Each folder has its own README with the tour, the files to read, and the exercises. This page is the map, the software to install, and the way to run a lesson.

## Required software

Install these before you start. Download the SDK and the runtimes from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).

| Software | Why this repo needs it |
| --- | --- |
| **.NET SDK 11.0.100** or a newer 11.0.x patch | `global.json` selects this SDK. It compiles every folder. One SDK is enough. |
| **.NET 11 runtime** | Folders 01 and 02 run on `net11.0`. The SDK 11 install includes this runtime. |
| **.NET 10 runtime** | Folder 03 runs on `net10.0`. |
| **.NET 9 runtime** | Folder 04 runs on `net9.0`. |
| **.NET 8 runtime** | Folder 05 runs on `net8.0`. |
| **.NET 7 runtime** | Folder 06 runs on `net7.0`. Optional. A newer runtime can run that lesson. See [Missing an older runtime](#missing-an-older-runtime). |
| **.NET 6 runtime** | Folder 07 runs on `net6.0`. Optional in the same way. |
| **PowerShell** | Every command in these READMEs is written for Windows PowerShell, from the repo root. |
| **SQL Server Express LocalDB** | Folder 02, from lesson 7 on, stores orders in the `MSSQLLocalDB` instance. The database name is `Orders`. |
| **sqlcmd** | Folder 02 uses it to read rows you just saved. It ships with the SQL Server command-line tools. |

These projects target modern .NET, `net6.0` through `net11.0`. They do not target the older .NET Framework 4.x. .NET 5 and .NET Core 3.1 are not installed on this machine, so the language path starts at .NET 6.

Check what is installed:

```powershell
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
```

`dotnet --version` should print `11.0.100` or a later `11.0` patch. `dotnet --list-runtimes` lists the `Microsoft.NETCore.App` versions you can run. The SDK 11 install already includes `11.0`. A missing older runtime shows up as a startup error that names the version, for example `net7.0`. You can install that runtime, or retarget the lesson as described below.

## Missing an older runtime

Newer .NET can build and run C# written for an older release. The features in folders 03 through 07 still compile when those projects target `net11.0`.

When a folder's runtime is not installed, change `TargetFramework` in that folder's three project files (the app, the class library, and the tests) to a version `dotnet --list-runtimes` does list. `net11.0` is the one the SDK already includes:

```xml
<TargetFramework>net11.0</TargetFramework>
```

Use the same value in all three files. In that folder's `file-based/Hello.cs`, change the matching line as well:

```csharp
#:property TargetFramework=net11.0
```

Run the tour again. The first printed line shows the runtime you chose, for example `11.0`. Put the original target back when you want that line to show the folder's own version, such as `6.0` or `7.0`.

Leave folders 01 and 02 on `net11.0`. Those lessons use C# 15 and the .NET 11 packages.

Folder 02 also uses a local tool, `dotnet-ef` 11.0.0, when a lesson adds a migration. Restore it once from the repo root:

```powershell
dotnet tool restore
```

## How to run a lesson

Work in one folder at a time. Open that folder's README, run the program, then read the files in the order that README lists.

1. Open a PowerShell window in this repo (the folder that contains `global.json`).
2. Read the short section below for the folder you picked, then open its README.
3. Run the console tour. The first lines print the runtime version. `6.0` means folder 07 is really on .NET 6, and the same check applies to 7, 8, 9, 10, and 11.
4. Read the source files in the listed order. Change one thing from the exercises.
5. Run that folder's tests. A passing test means the change still matches the lesson.
6. Stop a running API with Ctrl+C before you start it again. It listens on `http://localhost:5135`.

`dotnet run --project <csproj>` builds and starts a project. `dotnet test <csproj>` runs one test project. `dotnet run <file.cs>` compiles a single file and does not take `--project`.

A useful order is folder 01 (the C# 15 you will see in the API), then folder 02 (the API, lesson 2 through lesson 15). Folders 07, 06, 05, 04, and 03 are the language tours for .NET 6, 7, 8, 9, and 10. Do those when you want to see which language feature arrived with which release. Read them from 07 upward if you want the older C# first.

`global.json` pins SDK `11.0.100`. That SDK builds every folder below. The running process uses the runtime named in the project's `TargetFramework`.

## The folders

| Folder | What you learn | Target | C# |
| --- | --- | --- | --- |
| `src/07-dotnet-6` | The C# 10 features that arrived with .NET 6, the long-term support release before .NET 7 | `net6.0` | 10 |
| `src/06-dotnet-7` | The C# 11 features that arrived with .NET 7, the release before .NET 8 | `net7.0` | 11 |
| `src/05-dotnet-8` | The C# 12 features that arrived with .NET 8, the long-term support release before .NET 9 | `net8.0` | 12 |
| `src/04-dotnet-9` | The C# 13 features that arrived with .NET 9, the release before .NET 10 | `net9.0` | 13 |
| `src/03-dotnet-10` | The C# 14 features that arrived with .NET 10, the current long-term support release | `net10.0` | 14 |
| `src/01-dotnet-11` | The language the rest of the .NET 11 work uses: records, nullable references, unions, closed hierarchies, async | `net11.0` | 15 |
| `src/02-minimal-api` | One Orders API that grows from a single route into config, EF Core, JWT, Identity, SQL Server, customers, paging, cancel, and ship | `net11.0` | 15 |

.NET 11 and .NET 9 are standard-term releases (two years, and 18 months for .NET 9). .NET 10, .NET 8, and .NET 6 are long-term support releases (three years). .NET 7 is the standard-term release between .NET 6 and .NET 8.

## 01 — C# 15 on .NET 11

A class library, a console tour, and tests. Nothing here listens on a port. `Program.cs` walks records, nullable references, a `union` for success or a known error, a `closed` set of order states, `Task.WhenAll`, a collection expression, an extension indexer, and a labeled `break`.

`union` and `closed` are C# 15. The compiler rejects a `switch` that misses a case. The older folders show the same ideas without those keywords.

Start with `src/01-dotnet-11/README.md`.

```powershell
dotnet run --project src/01-dotnet-11/DotNet11.App
dotnet test src/01-dotnet-11/DotNet11.Tests
```

## 02 — the Orders minimal API

The backend path. It stays on .NET 11 and calls the library from folder 01. The lessons are one project that keeps growing:

| Lesson | What you add |
| --- | --- |
| 2 | `POST /orders` and `GET /orders/{id}` |
| 3 | Configuration and dependency injection |
| 4 | EF Core, introduced on SQLite |
| 5 | Validation and a JWT |
| 6 | Identity, password hashes, and the `clerk` role |
| 7 | SQL Server LocalDB |
| 8 | A customers resource |
| 9 | An order must belong to a customer |
| 10 | List one customer's orders |
| 11 | Page that list |
| 12 | Filter a page by SKU |
| 13 | Cancel an order |
| 14 | Ship an order |
| 15 | Filter a page by status |

The API listens on `http://localhost:5135`. Log in as `ada` / `Learn-dotnet-1` once lesson 5 is in place.

Start with `src/02-minimal-api/README.md`.

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

## 03 — C# 14 on .NET 10

The same kind of console tour as folder 01, aimed at the language .NET 10 selects. You practice the `field` keyword, extension members, null-conditional assignment, and `nameof` of an unbound generic. There is no `union` keyword here. A success-or-error value is an abstract record.

Start with `src/03-dotnet-10/README.md`.

```powershell
dotnet run --project src/03-dotnet-10/DotNet10.App
dotnet test src/03-dotnet-10/DotNet10.Tests
```

## 04 — C# 13 on .NET 9

The language tour for the release before .NET 10. You practice `params` on a span, the `\e` escape, `System.Threading.Lock`, partial properties, an index from the end inside an initializer, and passing a `ref struct` into a generic method.

Start with `src/04-dotnet-9/README.md`.

```powershell
dotnet run --project src/04-dotnet-9/DotNet9.App
dotnet test src/04-dotnet-9/DotNet9.Tests
```

## 05 — C# 12 on .NET 8

The language tour for the release before .NET 9. You practice primary constructors, collection expressions, a lambda with a default parameter, a `using` alias for a tuple, `ref readonly` parameters, and inline arrays.

Start with `src/05-dotnet-8/README.md`.

```powershell
dotnet run --project src/05-dotnet-8/DotNet8.App
dotnet test src/05-dotnet-8/DotNet8.Tests
```

## 06 — C# 11 on .NET 7

The language tour for the release before .NET 8. You practice raw string literals, `required` members, list patterns, a `file` local type, and UTF-8 string literals.

Start with `src/06-dotnet-7/README.md`.

```powershell
dotnet run --project src/06-dotnet-7/DotNet7.App
dotnet test src/06-dotnet-7/DotNet7.Tests
```

## 07 — C# 10 on .NET 6

The language tour for the long-term support release before .NET 7. You practice file-scoped namespaces, record structs, constant interpolated strings, extended property patterns, `CallerArgumentExpression`, and a parameterless constructor on a struct.

Start with `src/07-dotnet-6/README.md`.

```powershell
dotnet run --project src/07-dotnet-6/DotNet6.App
dotnet test src/07-dotnet-6/DotNet6.Tests
```

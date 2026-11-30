# 02 — the Orders minimal API

Folder 02 in the map at the repo root. The projects target **.NET 11** (`net11.0`, C# 15) and call the library in `src/01-dotnet-11`. One API grows through the lessons below. Commands are run from the repo root. File paths in the read lists are relative to this folder.

The API listens on `http://localhost:5135`. From lesson 5 onward, log in as `ada` with password `Learn-dotnet-1`. `guest` uses the same password and cannot place or cancel an order.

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

## Lesson 2 — run it

From the repo root:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

With the server running, send the requests in `Orders.Api/Orders.Api.http`, or:

```powershell
Invoke-RestMethod http://localhost:5135/orders -Method Post -ContentType application/json -Body '{"sku":"WID-1","quantity":2}'
```

`GET http://localhost:5135/openapi/v1.json` is the OpenAPI 3.2 document. Stop the server with Ctrl+C.

## What an ASP.NET Core process does

`Orders.Api` is a web project (`Microsoft.NET.Sdk.Web`). It references `DotNet11.Core` and does not copy the order rules into the web project. `Program.cs` builds a pipeline:

1. `WebApplication.CreateBuilder` creates the host and a service container.
2. `AddOpenApi` registers the document generator. `MapOpenApi` publishes it at `/openapi/v1.json` in Development. The document version is `3.2.0`.
3. `MapOrders` registers the routes. A request is matched by method and path, the JSON body becomes a `PlaceOrderRequest`, and the handler runs.

`PlaceOrderRequest` lives in the web project. `Order` and `OrderError` stay in the class library. The library does not reference ASP.NET.

## How the union becomes HTTP

`PlaceAsync` returns a `PlaceOutcome`. The handler switches on it:

- `OrderResponse` → **201 Created**. The body includes `placedAt`. `Location` is `/orders/{id}`.
- `OrderError` → **400 Bad Request**, body is `{ "code", "message" }`.

`GET /orders/{id}` returns the saved order, or **404** when that id does not exist. Lesson 4 is where the row is written.

JSON property names are camelCase: send `sku` and `quantity`.

The tests in `Orders.Api.Tests` boot the real pipeline with `WebApplicationFactory<Program>` and call it through `HttpClient`. `public partial class Program` at the bottom of `Program.cs` exists so the test project can see the entry point.

## Read in this order

1. `Orders.Api/Program.cs`
2. `Orders.Api/OrderEndpoints.cs`
3. `Orders.Api/PlaceOrderRequest.cs`
4. `Orders.Api.Tests/OrderEndpointTests.cs`
5. `Orders.Api/Orders.Api.http`

## Lesson 2 exercises

1. Run the API and send both `POST` requests in the `.http` file. Compare the status codes.
2. Open `http://localhost:5135/openapi/v1.json` and find the `201` and `400` responses under `/orders`.
3. Add `GET /health` that returns `{ "status": "ok" }`, then add a test next to `OrderEndpointTests` and run `dotnet test src/02-minimal-api/Orders.Api.Tests`.

Next lesson saves the accepted order.

## Lesson 3 — configuration and dependency injection

The same API now reads settings and calls a service the host creates. Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

`POST` a quantity of `2`, then a quantity of `6`. The second request returns **400** with `Quantity cannot exceed 5.`

## Where the values come from

Configuration is a stack. Later sources replace earlier ones for the same key.

| Source | What it sets here |
| --- | --- |
| `appsettings.json` | `Orders:IdPrefix` = `ord`, `Orders:MaxQuantity` = `100` |
| `appsettings.Development.json` | `Orders:MaxQuantity` = `5` |
| Environment variables and test overrides | Win over both files |

The launch profile sets `ASPNETCORE_ENVIRONMENT` to `Development`, so `dotnet run` loads the Development file and the cap is **5**. A Production host would keep the base cap of **100**. An environment variable named `Orders__MaxQuantity` (two underscores) maps to the key `Orders:MaxQuantity` and overrides the files.

`OrderOptions` is a plain class. `Bind` copies the `Orders` section onto it. `ValidateOnStart` runs those checks while the process is starting. `MaxQuantity` of `0` stops the host before it listens.

## What the container does

`Program.cs` registers `IOrderService` as scoped: one `OrderService` for each HTTP request. The handler asks for it with `[FromServices]`. `[FromBody]` is the JSON body. The container decides which argument is which from those attributes and from the types it knows.

`OrderService` takes `IOptions<OrderOptions>` and an `OrdersDb` context. `IOptions<T>.Value` is the bound object from startup. The service passes `IdPrefix` into `OrderPlacement.Place`, rejects a quantity above `MaxQuantity`, and saves an accepted order. The class library still has no reference to configuration, HTTP, or EF Core.

Scoped matters later. A database context is scoped. A singleton service cannot take a scoped dependency, so this application service is scoped now.

## Read in this order

1. `Orders.Api/appsettings.json`
2. `Orders.Api/appsettings.Development.json`
3. `Orders.Api/OrderOptions.cs`
4. `Orders.Api/Program.cs`
5. `Orders.Api/OrderService.cs`
6. `Orders.Api/OrderEndpoints.cs`

## Lesson 3 exercises

1. In `Orders.Api/appsettings.Development.json`, set `MaxQuantity` to `2`. `POST` a quantity of `3` and confirm the 400 message. Put the value back to `5`.
2. In a terminal, set `$env:Orders__IdPrefix = "wh"`, start the API, and `POST` a valid order. The id starts with `wh-`. Close that terminal when you are done so the variable does not linger.
3. Set `Orders:MaxQuantity` to `0` in the Development file and start the API. The process fails before it listens. Restore `5`.

Next lesson saves that accepted order.

## Lesson 4 — EF Core and SQLite

An accepted order is inserted into a database. `GET /orders/{id}` reads that row back. Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

`POST` a valid order. Copy the `id` from the response. `GET /orders/{id}` returns the same JSON, including `placedAt`. `GET /orders/missing` returns **404**. A quantity of `6` is still **400**, and that request does not insert a row.

The database is SQL Server LocalDB, database `Orders`. Lesson 7 explains that move. This lesson is where the EF model, `PersistedOrder`, and `MigrateAsync` were introduced, against SQLite. The console log still shows the SQL because Development logging turns on `Microsoft.EntityFrameworkCore.Database.Command`.

## What EF Core is doing

`OrdersDb` is a `DbContext`. `DbSet<PersistedOrder> Orders` is the `Orders` table. `OnModelCreating` sets the key, string lengths, and an index on `Sku`. The domain `Order` record stays in the class library. `PersistedOrder` is the row. `OrderResponse` is the JSON.

`ConnectionStrings:Orders` names the server and the database. At startup the host calls `MigrateAsync`. That applies `Orders.Api/Data/Migrations/20261127055332_InitialSqlServer.cs`, which creates the tables. This sample migrates on startup so the first `dotnet run` works. A deployed service usually runs migrations as its own release step.

`AddDbContext<OrdersDb>` registers the context as scoped. `OrderService` is scoped too, so one request gets one context and cannot share it with another request.

Each saved id is `{prefix}-{guid}`, so two orders for `WID-1` are two rows. The console lesson still calls `OrderPlacement.Place` directly and does not touch the database.

Create the next migration, after a model change, from the repo root:

```powershell
dotnet ef migrations add DescribeTheChange --project src/02-minimal-api/Orders.Api --output-dir Data/Migrations
```

`dotnet-ef` is a local tool pinned in `dotnet-tools.json` at the repo root. `dotnet tool restore` installs it.

## Read in this order

1. `Orders.Api/Data/PersistedOrder.cs`
2. `Orders.Api/Data/OrdersDb.cs`
3. `Orders.Api/Data/Migrations/20261127055332_InitialSqlServer.cs`
4. `Orders.Api/OrderService.cs`
5. `Orders.Api/Program.cs`
6. `Orders.Api/OrderEndpoints.cs`

## Lesson 4 exercises

1. `POST` two valid orders and `GET` each id. Confirm the ids differ and both `placedAt` values come back unchanged.
2. `POST` a quantity of `6`, then `GET` an id you invent. Both fail, and the database does not gain a row for the rejected order.
3. Add `public string? Note { get; set; }` to `PersistedOrder`, then run `dotnet ef migrations add AddNote --project src/02-minimal-api/Orders.Api --output-dir Data/Migrations`. Read the new `Up` method. Start the API and confirm an existing `GET` still works. You can delete that migration afterward with `dotnet ef migrations remove --project src/02-minimal-api/Orders.Api` if you want the model back to the lesson.

Next lesson requires a token before those routes will run.

## Lesson 5 — validation and bearer authentication

`POST /orders` and `GET /orders/{id}` now require a JWT. Invalid bodies are rejected before the handler runs. Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

Log in as `ada` with password `Learn-dotnet-1`. That password is only the seed value. The database stores a hash. Lesson 6 explains the accounts and the `clerk` role.

```powershell
$login = Invoke-RestMethod http://localhost:5135/login -Method Post -ContentType application/json -Body '{"username":"ada","password":"Learn-dotnet-1"}'
$headers = @{ Authorization = "Bearer $($login.token)" }
Invoke-RestMethod http://localhost:5135/orders -Method Post -ContentType application/json -Headers $headers -Body '{"sku":"WID-1","quantity":2}'
```

`Orders.Api/Orders.Api.http` logs in and sends the token for you.

## Two different 400s

`AddValidation()` checks DataAnnotations before the handler. `PlaceOrderRequest` says the SKU is required and the quantity is at least 1.

| Body | What rejects it | Response |
| --- | --- | --- |
| Missing token | Authentication middleware | **401** |
| `{"sku":"","quantity":1}` | Validation | **400** problem details, `Sku is required.` |
| `{"sku":"WID-1","quantity":0}` | Validation | **400** problem details, `Quantity must be at least 1.` |
| `{"sku":"WID-1","quantity":6}` | `OrderService` and Development config | **400** `{ "code": "quantity", "message": "Quantity cannot exceed 5." }` |
| Valid body and token | The handler saves the row | **201** |

A blank SKU never reaches `OrderPlacement`. The domain method still rejects a blank SKU for the console app and any other caller.

## What the token is

`POST /login` asks Identity whether the password matches the stored hash. A match returns a signed JWT that expires in one hour and includes the user's roles. `AddJwtBearer` checks the signature, issuer, audience, and lifetime. `POST /orders` requires the `clerk` role. `GET /orders/{id}` requires any authenticated caller.

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

Authentication reads the `Authorization: Bearer` header and builds a user. Authorization decides whether that user may call the route. Login stays anonymous. The signing key must be at least 32 characters or the host stops during startup.

## Read in this order

1. `Orders.Api/PlaceOrderRequest.cs`
2. `Orders.Api/appsettings.json`
3. `Orders.Api/Program.cs`
4. `Orders.Api/Auth/LoginEndpoints.cs`
5. `Orders.Api/Auth/JwtTokenIssuer.cs`
6. `Orders.Api/OrderEndpoints.cs`

## Lesson 5 exercises

1. `POST /orders` with no token and confirm **401**. Log in, then repeat the same body and confirm **201**.
2. Compare a quantity of `0` with a quantity of `6`. One body is a validation problem. The other is the `code` / `message` object from the service.
3. Log in as `guest` with the same password. `GET /orders/missing` returns **404**. `POST /orders` returns **403**.

## Lesson 6 — Identity, hashes, and roles

The password check is now ASP.NET Core Identity. `OrdersDb` extends `IdentityDbContext<AppUser>`, so the same database holds orders and users. `PasswordHash` on `AspNetUsers` stores the hash. The SQL Server migration that creates that column is `Orders.Api/Data/Migrations/20261127055332_InitialSqlServer.cs`.

On startup, after `MigrateAsync`, `IdentitySeed` creates any missing users from `Auth:SeedUsers`:

| Username | Password | Role | Can place an order |
| --- | --- | --- | --- |
| `ada` | `Learn-dotnet-1` | `clerk` | Yes |
| `guest` | `Learn-dotnet-1` | none | No |

The seed runs only when the username is missing. Changing the password in `appsettings.json` does not change a user that already exists. Drop the database and start again when you want the seed to run from scratch:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE Orders"
```

`UserManager.CreateAsync` hashes the password. Identity's default rules reject a password that is missing an uppercase letter, a lowercase letter, a digit, or a symbol, or that is shorter than 6 characters. `learn-dotnet` fails those rules. `Learn-dotnet-1` passes. `CheckPasswordAsync` compares a login attempt with the hash. The hash is not the password and cannot be reversed from the column.

`POST /orders` uses the `Clerk` policy, which requires the role `clerk`. The token includes that role as a claim. `guest` is authenticated, so a read returns **404** for an unknown id, and a place returns **403**. A missing token is still **401**.

## Read in this order

1. `Orders.Api/appsettings.json` — the `SeedUsers` array
2. `Orders.Api/Data/AppUser.cs`
3. `Orders.Api/Data/OrdersDb.cs` — `base.OnModelCreating`
4. `Orders.Api/Auth/IdentitySeed.cs`
5. `Orders.Api/Auth/LoginEndpoints.cs`
6. `Orders.Api/Program.cs` — `AddIdentityCore` and the `Clerk` policy

## Lesson 6 exercises

1. Log in as `guest` and as `ada`. Compare **403** on `POST /orders` with **201**.
2. In `Orders.Api/Data/Migrations/20261127055332_InitialSqlServer.cs`, find the `PasswordHash` column on `AspNetUsers`. It is `nvarchar(max)`.
3. Stop the API, drop the `Orders` database with the `sqlcmd` statement above, set `guest`'s password to `short`, and start the API. The seed fails and names the password rule. Restore `Learn-dotnet-1` and start again.

## Lesson 7 — SQL Server LocalDB

The EF model is unchanged. The provider is now SQL Server, through the LocalDB instance already installed on this machine (`MSSQLLocalDB`, SQL Server 2025). `UseSqlite` became `UseSqlServer`. The connection string names a server and a database instead of a file:

```text
Server=(localdb)\MSSQLLocalDB;Database=Orders;Trusted_Connection=True;TrustServerCertificate=True
```

`Trusted_Connection` uses your Windows account. There is no SQL password in the repo. `TrustServerCertificate` lets the local client accept LocalDB's certificate. `MigrateAsync` creates the `Orders` database the first time the API starts.

SQLite migrations cannot be applied to SQL Server. The old files described `TEXT` columns. They were replaced by one migration, `20261127055332_InitialSqlServer`, that creates `Orders` and the Identity tables together. `Sku` is `nvarchar(40)`. `PasswordHash` is `nvarchar(max)`.

The tests do not share that database. Each test host gets its own name, `OrdersTests_` plus a guid, and drops it when the host stops.

Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

Log in as `ada` and place an order, then read the row:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d Orders -Q "SELECT Id, Sku, Quantity FROM Orders"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d Orders -Q "SELECT UserName FROM AspNetUsers"
```

## Read in this order

1. `Orders.Api/appsettings.json` — `ConnectionStrings:Orders`
2. `Orders.Api/Program.cs` — `UseSqlServer`
3. `Orders.Api/Data/OrdersDbFactory.cs`
4. `Orders.Api/Data/Migrations/20261127055332_InitialSqlServer.cs` — `nvarchar` instead of `TEXT`
5. `Orders.Api.Tests/OrdersApiFactory.cs` — a separate database per test host

## Lesson 7 exercises

1. Place an order as `ada`, then run the `sqlcmd` query above. The `id` matches the **201** body.
2. In the migration, compare `Orders.Sku` (`nvarchar(40)`) with `AspNetUsers.PasswordHash` (`nvarchar(max)`).
3. Stop the API, drop `Orders`, and start it again. `MigrateAsync` recreates the database and the seed creates `ada` and `guest`.

## Lesson 8 — a second resource

`POST /customers` and `GET /customers/{id}` sit beside the order routes. Orders are unchanged. The new migration `Orders.Api/Data/Migrations/20261127060123_AddCustomers.cs` only creates the `Customers` table and a unique index on `Email`. That is the normal change after lesson 7: keep the provider, add a migration, leave the old one in place.

A clerk sends:

```json
{ "name": "Ada Lovelace", "email": "Ada@Example.com" }
```

Validation rejects a blank name and an email without `@` before the handler runs. A valid body returns **201** with an id that starts with `cus-`. The stored email is lowercase, `ada@example.com`. A second create for `ADA@example.com` returns **400**:

```json
{ "code": "email-taken", "message": "A customer with this email already exists." }
```

The service checks for that email first. The unique index `IX_Customers_Email` is the database rule if two requests pass the check together. `guest` can read a customer and cannot create one: **404** for an unknown id, **403** for `POST /customers`. A missing token is **401**.

Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

```powershell
$login = Invoke-RestMethod http://localhost:5135/login -Method Post -ContentType application/json -Body '{"username":"ada","password":"Learn-dotnet-1"}'
$headers = @{ Authorization = "Bearer $($login.token)" }
Invoke-RestMethod http://localhost:5135/customers -Method Post -ContentType application/json -Headers $headers -Body '{"name":"Ada Lovelace","email":"Ada@Example.com"}'
sqlcmd -S "(localdb)\MSSQLLocalDB" -d Orders -Q "SELECT Id, Name, Email FROM Customers"
```

## Read in this order

1. `Orders.Api/CreateCustomerRequest.cs`
2. `Orders.Api/Data/PersistedCustomer.cs`
3. `Orders.Api/Data/OrdersDb.cs` — the unique index
4. `Orders.Api/CustomerService.cs`
5. `Orders.Api/CustomerEndpoints.cs`
6. `Orders.Api/Data/Migrations/20261127060123_AddCustomers.cs`

## Lesson 8 exercises

1. Create a customer as `ada`, then `GET` that id. Create the same email again with different capitalization and confirm **400** `email-taken`.
2. Log in as `guest`. `GET /customers/missing` is **404**. `POST /customers` is **403**.
3. In `20261127060123_AddCustomers.cs`, confirm `Up` creates `Customers` and does not alter `Orders`.

## Lesson 9 — an order requires a customer

`POST /orders` now includes `customerId`. Create the customer first, then place the order for that id. `GET /orders/{id}` returns the same `customerId`. The domain method `OrderPlacement.Place` still only checks the SKU and the quantity. `OrderService` checks that the customer row exists, then saves `CustomerId` on the order.

| Body | What rejects it | Response |
| --- | --- | --- |
| `"customerId": ""` | Validation | **400** problem details, `CustomerId is required.` |
| `"customerId": "cus-missing"` | `OrderService` | **400** `{ "code": "customer", "message": "No customer has id 'cus-missing'." }` |
| A real customer id and quantity `6` | `OrderService` and Development config | **400** `Quantity cannot exceed 5.` |
| A real customer id, sku, and quantity | The handler saves the row | **201** |

The migration `Orders.Api/Data/Migrations/20261127060955_AddCustomerToOrders.cs` adds `Orders.CustomerId` and the foreign key `FK_Orders_Customers_CustomerId`. `OnDelete` is `Restrict`: deleting a customer who still has orders fails in SQL Server. The database already had an order from lesson 7, and that row had no customer. A required foreign key cannot be added while such a row exists, so `Up` deletes the rows in `Orders` first. Customers stay. A production migration would attach each old order to a real customer instead of deleting it.

Run the tests, then the API:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

```powershell
$login = Invoke-RestMethod http://localhost:5135/login -Method Post -ContentType application/json -Body '{"username":"ada","password":"Learn-dotnet-1"}'
$headers = @{ Authorization = "Bearer $($login.token)" }
$customer = Invoke-RestMethod http://localhost:5135/customers -Method Post -ContentType application/json -Headers $headers -Body '{"name":"Ada Lovelace","email":"Ada@Example.com"}'
Invoke-RestMethod http://localhost:5135/orders -Method Post -ContentType application/json -Headers $headers -Body "{`"customerId`":`"$($customer.id)`",`"sku`":`"WID-1`",`"quantity`":2}"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d Orders -Q "SELECT o.Id, o.Sku, c.Name FROM Orders o JOIN Customers c ON c.Id = o.CustomerId"
```

The email `ada@example.com` is already stored if you finished lesson 8. Use a new email, or the create returns **400** `email-taken` and you can place the order with `cus-1c82d68091124634a0a7272121673f37`.

## Read in this order

1. `Orders.Api/PlaceOrderRequest.cs` — `CustomerId`
2. `Orders.Api/OrderService.cs` — the customer check, then `OrderPlacement.Place`
3. `Orders.Api/Data/OrdersDb.cs` — `HasForeignKey` and `DeleteBehavior.Restrict`
4. `Orders.Api/Data/Migrations/20261127060955_AddCustomerToOrders.cs` — `DELETE FROM [Orders]` before the new column

## Lesson 9 exercises

1. Place an order for a customer you just created. `GET` the order and confirm `customerId` matches.
2. `POST /orders` with `cus-missing`. The response is **400** and `code` is `customer`. No row is inserted.
3. In `sqlcmd`, run `DELETE FROM Customers WHERE Email = 'ada@example.com'` after that customer has an order. SQL Server rejects the delete because of `FK_Orders_Customers_CustomerId`.

## Lesson 10 — list a customer's orders

`GET /customers/{id}/orders` returns that customer's orders, oldest first. Any authenticated caller can read the list, including `guest`. A missing token is **401**.

A missing customer is **404**, the same problem document as `GET /customers/{id}`. A customer who exists and has no orders is **200** with an empty `items` array. Lesson 11 wraps that array in a page. Those are different outcomes: one id is unknown, the other is a real customer with an empty order history.

The handler asks `ICustomerService` whether the customer exists, then `IOrderService.ListByCustomerAsync` reads the rows. The query filters on `Orders.CustomerId` and sorts by `PlacedAt`, then `Id`. The index `IX_Orders_CustomerId` from lesson 9 is the index that filter uses. No new migration is required.

Run the tests, then the API. Create a customer, place two orders, and list them:

```powershell
dotnet test src/02-minimal-api/Orders.Api.Tests
dotnet run --project src/02-minimal-api/Orders.Api --launch-profile http
```

```powershell
$login = Invoke-RestMethod http://localhost:5135/login -Method Post -ContentType application/json -Body '{"username":"ada","password":"Learn-dotnet-1"}'
$headers = @{ Authorization = "Bearer $($login.token)" }
$customer = Invoke-RestMethod http://localhost:5135/customers -Method Post -ContentType application/json -Headers $headers -Body '{"name":"Grace Hopper","email":"grace.list@example.com"}'
Invoke-RestMethod http://localhost:5135/orders -Method Post -ContentType application/json -Headers $headers -Body "{`"customerId`":`"$($customer.id)`",`"sku`":`"WID-1`",`"quantity`":1}"
Invoke-RestMethod http://localhost:5135/orders -Method Post -ContentType application/json -Headers $headers -Body "{`"customerId`":`"$($customer.id)`",`"sku`":`"WID-2`",`"quantity`":2}"
Invoke-RestMethod http://localhost:5135/customers/$($customer.id)/orders -Headers $headers
```

`GET /customers/cus-missing/orders` is **404**.

## Read in this order

1. `Orders.Api/CustomerEndpoints.cs` — `ListOrders`
2. `Orders.Api/OrderService.cs` — `ListByCustomerAsync`
3. `Orders.Api/Data/Migrations/20261127060955_AddCustomerToOrders.cs` — `IX_Orders_CustomerId`

## Lesson 10 exercises

1. Place two orders for one customer and one order for another. `GET /customers/{id}/orders` for the first customer returns only that customer's two orders, oldest first.
2. Create a customer and list orders before placing any. The status is **200** and `items` is empty.
3. Log in as `guest` and list the same customer. The list is **200**. `POST /orders` as `guest` is still **403**.

## Lesson 11 — page the list

`GET /customers/{id}/orders` no longer returns every order. The body is one page:

```json
{ "items": [], "page": 1, "pageSize": 20, "total": 0 }
```

Omit the query string and the defaults are page `1` and page size `20`. `?page=2&pageSize=2` skips the first two orders and returns the next two. `total` is the number of orders for that customer, not the number of rows in `items`. A page past the end is still **200**: `items` is empty and `total` stays the full count.

`page` must be at least 1. `pageSize` must be from 1 to 100. A bad value is **400** before the handler looks up the customer:

| Query | Response |
| --- | --- |
| `?page=0` | **400** `{ "code": "page", "message": "Page must be at least 1." }` |
| `?pageSize=101` | **400** `{ "code": "page-size", "message": "Page size must be from 1 to 100." }` |
| Unknown customer, valid page | **404** |
| Known customer, no orders | **200**, `items` empty, `total` 0 |

`ListByCustomerAsync` runs two SQL queries. `COUNT` produces `total`. `ORDER BY PlacedAt, Id OFFSET ... FETCH ...` produces `items`. SQL Server uses that `OFFSET`/`FETCH` shape for `Skip` and `Take`. Both queries filter on `CustomerId`, so both can use `IX_Orders_CustomerId`.

## Read in this order

1. `Orders.Api/OrderPage.cs`
2. `Orders.Api/CustomerEndpoints.cs` — the page checks, then the customer lookup
3. `Orders.Api/OrderService.cs` — `CountAsync`, then `Skip` and `Take`

## Lesson 11 exercises

1. Place three orders for one customer. `?page=1&pageSize=2` returns the two oldest. `?page=2&pageSize=2` returns the last one. Both bodies have `"total": 3`.
2. Request `?page=3&pageSize=2` for that customer. The status is **200**, `items` is empty, and `total` is still 3.
3. Request `?page=0` for `cus-missing`. The status is **400** and `code` is `page`, not **404**.

## Lesson 12 — filter a page by SKU

Add `sku` to the same route. The page then contains only orders whose stored SKU matches, and `total` counts only those rows. Leave `sku` off and the page is every order for the customer, with `"sku": null`.

```text
GET /customers/{id}/orders?sku=wid-1&page=1&pageSize=1
```

The handler trims `sku` before the query. The response repeats that trimmed value, so you can see which filter produced the page. The order row still has the SKU that was saved, such as `WID-1`. On this LocalDB the column collation is case-insensitive, so `wid-1` matches `WID-1`. A SKU that matches nothing is **200** with empty `items` and `"total": 0`. That customer exists. The filter simply found no rows.

A blank `sku` or one longer than 40 characters is **400** with code `sku`, before the customer lookup. 40 is the length of the `Orders.Sku` column.

| Query | Response |
| --- | --- |
| omitted `sku` | **200**, every order, `"sku": null` |
| `?sku=wid-1` | **200**, only that SKU, `total` is the match count |
| `?sku=NONE` for a real customer | **200**, `items` empty, `total` 0 |
| `?sku=` | **400** `{ "code": "sku", "message": "Sku is required." }` |
| Unknown customer, valid sku | **404** |

`Count` and the page query both add `AND Sku = @sku`, so `OFFSET` still pages inside the filtered set.

## Read in this order

1. `Orders.Api/CustomerEndpoints.cs` — trim `sku`, then the page checks
2. `Orders.Api/OrderService.cs` — the extra `Where` on `Sku`
3. `Orders.Api/OrderPage.cs` — the `Sku` field on the page

## Lesson 12 exercises

1. Place two `WID-1` orders and one `WID-2` order for the same customer. `?sku=WID-1` returns `"total": 2`. `?pageSize=1` with that filter returns one row and the same total.
2. `?sku=wid-1` returns those `WID-1` rows. The page's `sku` is `wid-1`. Each item's `sku` is still `WID-1`.
3. `?sku=` on `cus-missing` is **400** with code `sku`. `?sku=NONE` on a real customer is **200** and `total` is 0.

## Lesson 13 — cancel an order

Cancelling does not delete the row. `POST /orders/{id}/cancel` changes a submitted order to `cancelled` and records the reason. `GET /orders/{id}` and the customer page still return that order. A clerk sends:

```json
{ "reason": "customer asked" }
```

The domain method `OrderLifecycle.Cancel` decides whether the current `OrderStatus` may become `Cancelled`. A blank reason is rejected there for the console and the unit tests. On HTTP, `CancelOrderRequest` rejects a blank reason before the handler runs. A second cancel returns **400**:

```json
{ "code": "cancelled", "message": "Order 'ord-...' is already cancelled." }
```

The message in the product includes the id. `guest` is **403**. A missing id is **404**. A shipped order cannot be cancelled. Lesson 14 is how an order becomes shipped.

A new order is stored as `submitted`. Orders already in the database had no status column. Migration `20261127063308_AddOrderStatus` adds `Status` with default `submitted`, so those rows stay valid. `CancelReason` and `CancelledAt` are null until a cancel. This is the other way to change a table that already has rows: give the new required column a value the old rows can honestly use. Lesson 9 deleted rows because an order could not point at a customer that did not exist.

## Read in this order

1. `src/01-dotnet-11/DotNet11.Core/Orders/OrderLifecycle.cs`
2. `Orders.Api/CancelOrderRequest.cs`
3. `Orders.Api/OrderService.cs` — `CancelAsync`
4. `Orders.Api/OrderEndpoints.cs` — `POST /orders/{id}/cancel`
5. `Orders.Api/Data/Migrations/20261127063308_AddOrderStatus.cs`

## Lesson 13 exercises

1. Place an order and confirm `"status": "submitted"`. Cancel it with a reason. `GET` the same id and confirm `cancelled`, the trimmed reason, and `cancelledAt`.
2. Cancel that id again. The status is **400** and `code` is `cancelled`. The customer page still lists the order.
3. In `OrderLifecycle.cs`, find the `Shipped` arm. A shipped order is not cancelled.

## Lesson 14 — ship an order

`POST /orders/{id}/ship` moves a submitted order to `shipped` and stores the tracking number. A clerk sends:

```json
{ "trackingNumber": "1Z999" }
```

`OrderLifecycle.Ship` trims the tracking number and allows the move only from `Draft` or `Submitted`. A cancelled order cannot be shipped. A shipped order cannot be shipped again, and `OrderLifecycle.Cancel` still refuses to cancel it. The row stays. `GET` and the customer page show `status`, `trackingNumber`, and `shippedAt`.

| Request | Result |
| --- | --- |
| Ship a submitted order | **200**, `"status": "shipped"`, trimmed tracking number |
| Ship that id again | **400** `{ "code": "shipped", "message": "Order '...' is already shipped." }` |
| Cancel a shipped order | **400** `{ "code": "shipped", "message": "Order '...' has shipped and cannot be cancelled." }` |
| Ship a cancelled order | **400** `{ "code": "cancelled", "message": "Order '...' is cancelled and cannot be shipped." }` |
| Blank tracking number | **400** validation, `Tracking number is required.` |
| `guest` | **403** |
| Unknown id | **404** |

`TrackingNumber` is nullable and at most 40 characters. Existing rows do not need a value, so migration `AddShipment` adds the column without a default. `ShippedAt` is null until the order ships.

## Read in this order

1. `src/01-dotnet-11/DotNet11.Core/Orders/OrderLifecycle.cs` — `Ship`
2. `Orders.Api/ShipOrderRequest.cs`
3. `Orders.Api/OrderService.cs` — `ShipAsync`, and the shipped arm of `CancelAsync`
4. `Orders.Api/OrderEndpoints.cs` — `POST /orders/{id}/ship`
5. `Orders.Api/Data/Migrations/20261127063805_AddShipment.cs`

## Lesson 14 exercises

1. Place an order and ship it with `  1Z999  `. `GET` the id. `status` is `shipped`, `trackingNumber` is `1Z999`, and `shippedAt` is set.
2. Ship that id again, then cancel it. Both are **400** with code `shipped`, and the messages differ.
3. Cancel a different order, then ship it. The status is **400**, code `cancelled`.

## Lesson 15 — filter a page by status

Add `status` to the same list. The page then contains only orders in that status, and `total` counts only those rows. Leave `status` off and the page is every order for the customer, with `"status": null` on the page. Each order still has its own `status` field.

```text
GET /customers/{id}/orders?status=shipped
```

The handler trims the value and lowercases it, so `SHIPPED` is stored on the page as `shipped`. The allowed values are `submitted`, `cancelled`, and `shipped`. `draft` is a domain status, and this API never saves one, so it is not a valid filter. A status that is allowed but matches nothing is **200** with empty `items` and `"total": 0`.

`sku` and `status` combine. `?status=shipped&sku=WID-1` counts only shipped orders for that SKU. Both filters are `AND` predicates on the same query, including the `COUNT`.

| Query | Result |
| --- | --- |
| omitted `status` | **200**, every order, page `"status": null` |
| `?status=cancelled` | **200**, only cancelled orders |
| `?status=shipped` when none are shipped | **200**, `items` empty, `total` 0 |
| `?status=` | **400** `{ "code": "status", "message": "Status is required." }` |
| `?status=delivered` | **400** `Status must be submitted, cancelled, or shipped.` |
| Unknown customer, valid status | **404** |

A bad status is rejected before the customer lookup.

## Read in this order

1. `Orders.Api/CancelOrderRequest.cs` — `OrderStatuses.TryNormalize`
2. `Orders.Api/CustomerEndpoints.cs` — the status check beside the sku check
3. `Orders.Api/OrderService.cs` — the extra `Where` on `Status`
4. `Orders.Api/OrderPage.cs` — the page's `Status` field

## Lesson 15 exercises

1. For one customer, leave one order submitted, cancel a second, and ship a third. `?status=cancelled` returns `"total": 1`. The unfiltered page returns `"total": 3` and `"status": null`.
2. `?status=SHIPPED` returns the shipped order, and the page's `status` is `shipped`.
3. `?status=delivered` on `cus-missing` is **400** with code `status`. `?status=shipped&sku=WID-2` is **200** and `total` is 0 when the shipped order is `WID-1`.

A later lesson can add a clerk route that pages every customer's orders, not only one customer's. Say when you want that.

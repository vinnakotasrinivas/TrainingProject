using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DotNet11.Core.Orders;

namespace Orders.Api.Tests;

public class CustomerEndpointTests : IClassFixture<OrdersApiFactory>, IAsyncLifetime
{
    private readonly OrdersApiFactory _factory;
    private readonly HttpClient _client;

    public CustomerEndpointTests(OrdersApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync() => await AuthenticateAsync(_client, "ada");

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Create_SavesTheCustomer()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Ada Lovelace", "Ada@Example.com"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        CustomerResponse? customer = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.NotNull(customer);
        Assert.StartsWith("cus-", customer.Id, StringComparison.Ordinal);
        Assert.Equal("Ada Lovelace", customer.Name);
        Assert.Equal("ada@example.com", customer.Email);
        Assert.EndsWith($"/customers/{customer.Id}", response.Headers.Location?.ToString(), StringComparison.Ordinal);

        using HttpResponseMessage fetched = await _client.GetAsync($"/customers/{customer.Id}");
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        CustomerResponse? stored = await fetched.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.Equal(customer, stored);
    }

    [Fact]
    public async Task Create_DuplicateEmail_IsRejected()
    {
        using HttpResponseMessage first = await _client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Grace Hopper", "grace@example.com"));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        using HttpResponseMessage again = await _client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Grace M. Hopper", "GRACE@example.com"));
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);

        CustomerError? error = await again.Content.ReadFromJsonAsync<CustomerError>();
        Assert.Equal("email-taken", error?.Code);
        Assert.Equal("A customer with this email already exists.", error?.Message);
    }

    [Theory]
    [InlineData("", "ada@example.com", "Name is required.")]
    [InlineData(" ", "ada@example.com", "Name is required.")]
    [InlineData("Ada", "not-an-email", "Email is not valid.")]
    public async Task Create_InvalidBody_IsRejectedByValidation(string name, string email, string message)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest(name, email));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains(message, body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_WithoutAToken_ReturnsUnauthorized()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient anonymous = factory.CreateClient();

        using HttpResponseMessage response = await anonymous.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Ada Lovelace", "ada@example.com"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Guest_CanRead_AndCannotCreate()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient client = factory.CreateClient();
        await AuthenticateAsync(client, "guest");

        using HttpResponseMessage read = await client.GetAsync("/customers/missing");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        string body = await read.Content.ReadAsStringAsync();
        Assert.Contains("No customer has id", body, StringComparison.Ordinal);

        using HttpResponseMessage create = await client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Ada Lovelace", "ada@example.com"));
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }

    [Fact]
    public async Task OpenApi_DescribesCustomers()
    {
        using HttpResponseMessage response = await _client.GetAsync("/openapi/v1.json");
        response.EnsureSuccessStatusCode();

        using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        JsonElement create = document.RootElement.GetProperty("paths").GetProperty("/customers").GetProperty("post");
        Assert.True(create.GetProperty("responses").TryGetProperty("201", out _));
        Assert.True(create.GetProperty("responses").TryGetProperty("400", out _));

        JsonElement lookup = document.RootElement.GetProperty("paths").GetProperty("/customers/{id}").GetProperty("get");
        Assert.True(lookup.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(lookup.GetProperty("responses").TryGetProperty("404", out _));

        JsonElement orders = document.RootElement.GetProperty("paths").GetProperty("/customers/{id}/orders").GetProperty("get");
        Assert.True(orders.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(orders.GetProperty("responses").TryGetProperty("404", out _));
    }

    [Fact]
    public async Task ListOrders_ReturnsOnlyThatCustomersOrders()
    {
        string firstCustomer = await CreateCustomerAsync("one");
        string secondCustomer = await CreateCustomerAsync("two");
        OrderResponse first = await PlaceAsync(firstCustomer, "WID-1", 1);
        OrderResponse second = await PlaceAsync(firstCustomer, "WID-2", 2);
        OrderResponse other = await PlaceAsync(secondCustomer, "WID-9", 1);

        OrderPage listed = await ListAsync(firstCustomer);

        Assert.Equal(2, listed.Total);
        Assert.Equal(1, listed.Page);
        Assert.Equal(OrderListLimits.DefaultPageSize, listed.PageSize);
        Assert.Null(listed.Sku);
        Assert.Null(listed.Status);
        Assert.Equal(
            new[] { first, second }.OrderBy(order => order.PlacedAt).ThenBy(order => order.Id).Select(order => order.Id),
            listed.Items.Select(order => order.Id));
        Assert.All(listed.Items, order => Assert.Equal(firstCustomer, order.CustomerId));
        Assert.DoesNotContain(listed.Items, order => order.Id == other.Id);
    }

    [Fact]
    public async Task ListOrders_EmptyCustomer_ReturnsEmptyArray()
    {
        string customerId = await CreateCustomerAsync("empty");

        OrderPage listed = await ListAsync(customerId);

        Assert.Empty(listed.Items);
        Assert.Equal(0, listed.Total);
        Assert.Equal(1, listed.Page);
        Assert.Equal(OrderListLimits.DefaultPageSize, listed.PageSize);
    }

    [Fact]
    public async Task ListOrders_MissingCustomer_ReturnsNotFound()
    {
        using HttpResponseMessage response = await _client.GetAsync("/customers/cus-missing/orders");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("No customer has id 'cus-missing'.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ListOrders_WithoutAToken_ReturnsUnauthorized()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient anonymous = factory.CreateClient();

        using HttpResponseMessage response = await anonymous.GetAsync("/customers/cus-missing/orders");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Guest_CanListOrders()
    {
        string customerId = await CreateCustomerAsync("guest-read");
        await PlaceAsync(customerId, "WID-1", 1);

        HttpClient guest = _factory.CreateClient();
        await AuthenticateAsync(guest, "guest");
        using HttpResponseMessage response = await guest.GetAsync($"/customers/{customerId}/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        OrderPage? listed = await response.Content.ReadFromJsonAsync<OrderPage>();
        Assert.NotNull(listed);
        Assert.Single(listed.Items);
        Assert.Equal(customerId, listed.Items[0].CustomerId);
    }

    [Fact]
    public async Task ListOrders_PagesOldestFirst()
    {
        string customerId = await CreateCustomerAsync("paged");
        OrderResponse first = await PlaceAsync(customerId, "WID-1", 1);
        OrderResponse second = await PlaceAsync(customerId, "WID-2", 1);
        OrderResponse third = await PlaceAsync(customerId, "WID-3", 1);
        OrderResponse[] ordered = new[] { first, second, third }
            .OrderBy(order => order.PlacedAt)
            .ThenBy(order => order.Id)
            .ToArray();

        OrderPage page1 = await ListAsync(customerId, page: 1, pageSize: 2);
        OrderPage page2 = await ListAsync(customerId, page: 2, pageSize: 2);
        OrderPage page3 = await ListAsync(customerId, page: 3, pageSize: 2);

        Assert.Equal(3, page1.Total);
        Assert.Equal(ordered.Take(2).Select(order => order.Id), page1.Items.Select(order => order.Id));
        Assert.Equal(3, page2.Total);
        Assert.Equal(ordered.Skip(2).Select(order => order.Id), page2.Items.Select(order => order.Id));
        Assert.Equal(3, page3.Total);
        Assert.Empty(page3.Items);
    }

    [Theory]
    [InlineData("page=0", "page", "Page must be at least 1.")]
    [InlineData("pageSize=0", "page-size", "Page size must be from 1 to 100.")]
    [InlineData("pageSize=101", "page-size", "Page size must be from 1 to 100.")]
    public async Task ListOrders_RejectsABadPage(string query, string code, string message)
    {
        using HttpResponseMessage response = await _client.GetAsync($"/customers/cus-missing/orders?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal(code, error?.Code);
        Assert.Equal(message, error?.Message);
    }

    [Fact]
    public async Task ListOrders_FiltersBySku()
    {
        string customerId = await CreateCustomerAsync("filtered");
        string otherCustomer = await CreateCustomerAsync("filtered-other");
        OrderResponse first = await PlaceAsync(customerId, "WID-1", 1);
        OrderResponse second = await PlaceAsync(customerId, "WID-1", 2);
        await PlaceAsync(customerId, "WID-2", 1);
        await PlaceAsync(otherCustomer, "WID-1", 1);
        OrderResponse[] sameSku = new[] { first, second }
            .OrderBy(order => order.PlacedAt)
            .ThenBy(order => order.Id)
            .ToArray();

        OrderPage filtered = await ListAsync(customerId, sku: " wid-1 ");
        OrderPage page = await ListAsync(customerId, page: 1, pageSize: 1, sku: "WID-1");
        OrderPage none = await ListAsync(customerId, sku: "NONE");

        Assert.Equal("wid-1", filtered.Sku);
        Assert.Equal(2, filtered.Total);
        Assert.Equal(sameSku.Select(order => order.Id), filtered.Items.Select(order => order.Id));
        Assert.All(filtered.Items, order => Assert.Equal("WID-1", order.Sku));
        Assert.Equal(2, page.Total);
        Assert.Equal(sameSku[0].Id, Assert.Single(page.Items).Id);
        Assert.Equal("NONE", none.Sku);
        Assert.Equal(0, none.Total);
        Assert.Empty(none.Items);
    }

    [Theory]
    [InlineData("sku=", "Sku is required.")]
    [InlineData("sku=%20", "Sku is required.")]
    [InlineData("sku=ABCDEFGHIJABCDEFGHIJABCDEFGHIJABCDEFGHIJA", "Sku must be 1 to 40 characters.")]
    public async Task ListOrders_RejectsABadSku(string query, string message)
    {
        using HttpResponseMessage response = await _client.GetAsync($"/customers/cus-missing/orders?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("sku", error?.Code);
        Assert.Equal(message, error?.Message);
    }

    [Fact]
    public async Task ListOrders_FiltersByStatus()
    {
        string customerId = await CreateCustomerAsync("status");
        OrderResponse submitted = await PlaceAsync(customerId, "WID-1", 1);
        OrderResponse cancelled = await PlaceAsync(customerId, "WID-2", 1);
        OrderResponse shipped = await PlaceAsync(customerId, "WID-1", 1);

        using HttpResponseMessage cancel = await _client.PostAsJsonAsync(
            $"/orders/{cancelled.Id}/cancel",
            new CancelOrderRequest("customer asked"));
        cancel.EnsureSuccessStatusCode();
        using HttpResponseMessage ship = await _client.PostAsJsonAsync(
            $"/orders/{shipped.Id}/ship",
            new ShipOrderRequest("1Z999"));
        ship.EnsureSuccessStatusCode();

        OrderPage all = await ListAsync(customerId);
        OrderPage onlyCancelled = await ListAsync(customerId, status: " CANCELLED ");
        OrderPage shippedWide = await ListAsync(customerId, status: "shipped", sku: "WID-1");
        OrderPage shippedOtherSku = await ListAsync(customerId, status: "shipped", sku: "WID-2");

        Assert.Equal(3, all.Total);
        Assert.Null(all.Status);
        Assert.Equal("cancelled", onlyCancelled.Status);
        Assert.Equal(1, onlyCancelled.Total);
        Assert.Equal(cancelled.Id, Assert.Single(onlyCancelled.Items).Id);
        Assert.Equal(OrderStatuses.Cancelled, onlyCancelled.Items[0].Status);
        Assert.Equal(submitted.Id, all.Items.Single(order => order.Status == OrderStatuses.Submitted).Id);
        Assert.Equal("shipped", shippedWide.Status);
        Assert.Equal("WID-1", shippedWide.Sku);
        Assert.Equal(shipped.Id, Assert.Single(shippedWide.Items).Id);
        Assert.Equal(0, shippedOtherSku.Total);
        Assert.Empty(shippedOtherSku.Items);
    }

    [Theory]
    [InlineData("status=", "Status is required.")]
    [InlineData("status=%20", "Status is required.")]
    [InlineData("status=delivered", "Status must be submitted, cancelled, or shipped.")]
    [InlineData("status=draft", "Status must be submitted, cancelled, or shipped.")]
    public async Task ListOrders_RejectsABadStatus(string query, string message)
    {
        using HttpResponseMessage response = await _client.GetAsync($"/customers/cus-missing/orders?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("status", error?.Code);
        Assert.Equal(message, error?.Message);
    }

    private async Task<string> CreateCustomerAsync(string label)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest(label, $"{label}-{Guid.NewGuid():N}@example.com"));
        response.EnsureSuccessStatusCode();

        CustomerResponse? customer = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.False(string.IsNullOrWhiteSpace(customer?.Id));
        return customer!.Id;
    }

    private async Task<OrderResponse> PlaceAsync(string customerId, string sku, int quantity)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, sku, quantity));
        response.EnsureSuccessStatusCode();

        OrderResponse? order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        return order;
    }

    private async Task<OrderPage> ListAsync(
        string customerId,
        int? page = null,
        int? pageSize = null,
        string? sku = null,
        string? status = null)
    {
        var parameters = new List<string>();
        if (page is not null)
        {
            parameters.Add($"page={page}");
        }

        if (pageSize is not null)
        {
            parameters.Add($"pageSize={pageSize}");
        }

        if (sku is not null)
        {
            parameters.Add($"sku={Uri.EscapeDataString(sku)}");
        }

        if (status is not null)
        {
            parameters.Add($"status={Uri.EscapeDataString(status)}");
        }

        string query = parameters.Count == 0 ? "" : "?" + string.Join("&", parameters);
        using HttpResponseMessage response = await _client.GetAsync($"/customers/{customerId}/orders{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        OrderPage? pageBody = await response.Content.ReadFromJsonAsync<OrderPage>();
        Assert.NotNull(pageBody);
        return pageBody;
    }

    private static async Task AuthenticateAsync(HttpClient client, string username)
    {
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/login",
            new LoginRequest(username, "Learn-dotnet-1"));
        response.EnsureSuccessStatusCode();

        LoginResponse? login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrWhiteSpace(login?.Token));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
    }
}

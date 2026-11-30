using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DotNet11.Core.Orders;
using Orders.Api;

namespace Orders.Api.Tests;

public class OrderEndpointTests : IClassFixture<OrdersApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;

    public OrderEndpointTests(OrdersApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync() => await AuthenticateAsync(_client);

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Place_WithoutAToken_ReturnsUnauthorized()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient anonymous = factory.CreateClient();

        using HttpResponseMessage response = await anonymous.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest("cus-missing", "WID-1", 1));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_RejectsAWrongPassword()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient anonymous = factory.CreateClient();

        using HttpResponseMessage response = await anonymous.PostAsJsonAsync(
            "/login",
            new LoginRequest("ada", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Place_ValidRequest_SavesTheOrder()
    {
        string customerId = await CreateCustomerAsync(_client);
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 2));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        OrderResponse? order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        Assert.StartsWith("ord-", order.Id, StringComparison.Ordinal);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal("WID-1", order.Sku);
        Assert.Equal(2, order.Quantity);
        Assert.Equal(OrderStatuses.Submitted, order.Status);
        Assert.Null(order.CancelReason);
        Assert.Null(order.CancelledAt);
        Assert.EndsWith($"/orders/{order.Id}", response.Headers.Location?.ToString(), StringComparison.Ordinal);

        using HttpResponseMessage fetched = await _client.GetAsync($"/orders/{order.Id}");
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        OrderResponse? stored = await fetched.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.Equal(order, stored);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Place_BlankSku_IsRejectedByValidation(string sku)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest("cus-missing", sku, 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Sku is required.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Place_QuantityZero_IsRejectedByValidation()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest("cus-missing", "WID-2", 0));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Quantity must be at least 1.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Place_QuantityAboveTheDevelopmentLimit_ReturnsBadRequest()
    {
        string customerId = await CreateCustomerAsync(_client);
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 6));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("quantity", error?.Code);
        Assert.Equal("Quantity cannot exceed 5.", error?.Message);
    }

    [Fact]
    public async Task Place_UsesTheConfiguredIdPrefix()
    {
        await using var factory = new OrdersApiFactory()
            .Configure(builder => builder.UseSetting("Orders:IdPrefix", "so"));
        HttpClient client = factory.CreateClient();
        await AuthenticateAsync(client);
        string customerId = await CreateCustomerAsync(client);

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 2));

        OrderResponse? order = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.StartsWith("so-", order?.Id, StringComparison.Ordinal);
    }

    [Fact]
    public void MaxQuantity_Zero_FailsDuringStartup()
    {
        using var factory = new OrdersApiFactory()
            .Configure(builder => builder.UseSetting("Orders:MaxQuantity", "0"));

        Exception exception = Assert.ThrowsAny<Exception>(() => factory.CreateClient());
        Assert.Contains("Orders:MaxQuantity", exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_ReportsThatNothingIsStored()
    {
        using HttpResponseMessage response = await _client.GetAsync("/orders/ord-WID-1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("No order has id", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OpenApi_DescribesPostOrdersAsVersion32()
    {
        using HttpResponseMessage response = await _client.GetAsync("/openapi/v1.json");
        response.EnsureSuccessStatusCode();

        using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("3.2.0", document.RootElement.GetProperty("openapi").GetString());

        JsonElement place = document.RootElement.GetProperty("paths").GetProperty("/orders").GetProperty("post");
        Assert.True(place.GetProperty("responses").TryGetProperty("201", out _));
        Assert.True(place.GetProperty("responses").TryGetProperty("400", out _));

        JsonElement lookup = document.RootElement.GetProperty("paths").GetProperty("/orders/{id}").GetProperty("get");
        Assert.True(lookup.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(lookup.GetProperty("responses").TryGetProperty("404", out _));

        JsonElement cancel = document.RootElement.GetProperty("paths").GetProperty("/orders/{id}/cancel").GetProperty("post");
        Assert.True(cancel.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(cancel.GetProperty("responses").TryGetProperty("400", out _));
        Assert.True(cancel.GetProperty("responses").TryGetProperty("404", out _));

        JsonElement ship = document.RootElement.GetProperty("paths").GetProperty("/orders/{id}/ship").GetProperty("post");
        Assert.True(ship.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(ship.GetProperty("responses").TryGetProperty("400", out _));
        Assert.True(ship.GetProperty("responses").TryGetProperty("404", out _));
    }

    [Fact]
    public async Task Guest_CanRead_AndCannotPlace()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient client = factory.CreateClient();
        await AuthenticateAsync(client, "guest");

        using HttpResponseMessage read = await client.GetAsync("/orders/missing");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);

        using HttpResponseMessage place = await client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest("cus-missing", "WID-1", 1));
        Assert.Equal(HttpStatusCode.Forbidden, place.StatusCode);
    }

    [Fact]
    public async Task Place_UnknownCustomer_IsRejected()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest("cus-missing", "WID-1", 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("customer", error?.Code);
        Assert.Equal("No customer has id 'cus-missing'.", error?.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Place_BlankCustomerId_IsRejectedByValidation(string customerId)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("CustomerId is required.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cancel_MarksTheOrderCancelled_AndKeepsTheRow()
    {
        string customerId = await CreateCustomerAsync(_client);
        using HttpResponseMessage placed = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 1));
        OrderResponse? created = await placed.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(created);

        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/cancel",
            new CancelOrderRequest("  customer asked  "));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        OrderResponse? cancelled = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(cancelled);
        Assert.Equal(created.Id, cancelled.Id);
        Assert.Equal(OrderStatuses.Cancelled, cancelled.Status);
        Assert.Equal("customer asked", cancelled.CancelReason);
        Assert.NotNull(cancelled.CancelledAt);

        using HttpResponseMessage again = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/cancel",
            new CancelOrderRequest("again"));
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        OrderError? error = await again.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("cancelled", error?.Code);
        Assert.Equal($"Order '{created.Id}' is already cancelled.", error?.Message);

        using HttpResponseMessage listed = await _client.GetAsync($"/customers/{customerId}/orders");
        OrderPage? page = await listed.Content.ReadFromJsonAsync<OrderPage>();
        Assert.Contains(page!.Items, order => order.Id == created.Id && order.Status == OrderStatuses.Cancelled);
    }

    [Fact]
    public async Task Cancel_MissingOrder_ReturnsNotFound()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders/ord-missing/cancel",
            new CancelOrderRequest("customer asked"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("No order has id 'ord-missing'.", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Cancel_BlankReason_IsRejectedByValidation(string reason)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders/ord-missing/cancel",
            new CancelOrderRequest(reason));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Reason is required.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Guest_CannotCancel()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient client = factory.CreateClient();
        await AuthenticateAsync(client, "guest");

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/orders/ord-missing/cancel",
            new CancelOrderRequest("customer asked"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Ship_StoresTheTrackingNumber_AndBlocksCancel()
    {
        string customerId = await CreateCustomerAsync(_client);
        using HttpResponseMessage placed = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 1));
        OrderResponse? created = await placed.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(created);

        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/ship",
            new ShipOrderRequest("  1Z999  "));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        OrderResponse? shipped = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(shipped);
        Assert.Equal(OrderStatuses.Shipped, shipped.Status);
        Assert.Equal("1Z999", shipped.TrackingNumber);
        Assert.NotNull(shipped.ShippedAt);
        Assert.Null(shipped.CancelReason);

        using HttpResponseMessage again = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/ship",
            new ShipOrderRequest("1Z000"));
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        OrderError? shippedAgain = await again.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("shipped", shippedAgain?.Code);
        Assert.Equal($"Order '{created.Id}' is already shipped.", shippedAgain?.Message);

        using HttpResponseMessage cancel = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/cancel",
            new CancelOrderRequest("too late"));
        Assert.Equal(HttpStatusCode.BadRequest, cancel.StatusCode);
        OrderError? blocked = await cancel.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("shipped", blocked?.Code);
        Assert.Equal($"Order '{created.Id}' has shipped and cannot be cancelled.", blocked?.Message);
    }

    [Fact]
    public async Task Ship_CancelledOrder_IsRejected()
    {
        string customerId = await CreateCustomerAsync(_client);
        using HttpResponseMessage placed = await _client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest(customerId, "WID-1", 1));
        OrderResponse? created = await placed.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(created);
        using HttpResponseMessage cancelled = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/cancel",
            new CancelOrderRequest("customer asked"));
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);

        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/orders/{created.Id}/ship",
            new ShipOrderRequest("1Z999"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        OrderError? error = await response.Content.ReadFromJsonAsync<OrderError>();
        Assert.Equal("cancelled", error?.Code);
        Assert.Equal($"Order '{created.Id}' is cancelled and cannot be shipped.", error?.Message);
    }

    [Fact]
    public async Task Ship_MissingOrder_ReturnsNotFound()
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders/ord-missing/ship",
            new ShipOrderRequest("1Z999"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("No order has id 'ord-missing'.", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Ship_BlankTrackingNumber_IsRejectedByValidation(string trackingNumber)
    {
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/orders/ord-missing/ship",
            new ShipOrderRequest(trackingNumber));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Tracking number is required.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Guest_CannotShip()
    {
        await using var factory = new OrdersApiFactory();
        HttpClient client = factory.CreateClient();
        await AuthenticateAsync(client, "guest");

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/orders/ord-missing/ship",
            new ShipOrderRequest("1Z999"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static async Task<string> CreateCustomerAsync(HttpClient client)
    {
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/customers",
            new CreateCustomerRequest("Ada Lovelace", $"ada-{Guid.NewGuid():N}@example.com"));
        response.EnsureSuccessStatusCode();

        CustomerResponse? customer = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.False(string.IsNullOrWhiteSpace(customer?.Id));
        return customer!.Id;
    }

    private static Task AuthenticateAsync(HttpClient client) =>
        AuthenticateAsync(client, "ada");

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

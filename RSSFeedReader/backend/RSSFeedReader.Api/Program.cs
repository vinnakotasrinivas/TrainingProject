using RSSFeedReader.Api.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<SubscriptionStore>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5213", "https://localhost:7025")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapGet("/api/subscriptions", (SubscriptionStore store) => store.List());

app.MapPost("/api/subscriptions", (AddSubscriptionRequest? request, SubscriptionStore store) =>
    store.Add(request?.Address));

app.Run();

record AddSubscriptionRequest(string? Address);

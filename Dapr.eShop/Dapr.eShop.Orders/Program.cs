var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseHttpsRedirection();

app.MapPost("/process-order", async (OrderRequest request) =>
{ 
    await ProcessOrderAsync(request);
    return Results.Ok($"Order {request.OrderId} confirmation # {Guid.NewGuid().ToString()[..8]}");
});

app.Run();

async Task ProcessOrderAsync (OrderRequest request)
{
    await Task.Delay(100); // simulate the work
}

public record OrderRequest(string OrderId, string CustomerId, List<string> Items);
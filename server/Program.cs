var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PositionStore>();

// Errors are sent as JSON. JSON that can't be read gives a plain 400 answer
// instead of the long developer error page.
builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = false);

var app = builder.Build();

app.UseStatusCodePages();

// A bus reports where it is. "updated" is false when the server already has
// a position from the same time or later, so this one was not saved.
app.MapPost("/api/positions", (PositionRequest request, PositionStore store) =>
{
    var errors = request.Validate(DateTimeOffset.UtcNow);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var updated = store.Update(request.ToPosition());
    return Results.Ok(new { updated });
});

// The latest position of every bus.
app.MapGet("/api/positions", (PositionStore store) => store.GetAll());

app.Run();

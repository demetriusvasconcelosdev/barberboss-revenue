using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var entries = new ConcurrentDictionary<Guid, Entry>();
var group = app.MapGroup("/revenue");
group.MapGet("/", () => entries.ToArray());
group.MapGet("/{id:guid}", (Guid id) => entries.TryGetValue(id, out var value) ? Results.Ok(value) : Results.NotFound());
group.MapPost("/", (Entry value) =>
{
    if (!value.Valid()) return Results.BadRequest();
    var id = Guid.NewGuid();
    entries[id] = value;
    return Results.Created("/revenue/" + id, new { id, value });
});
group.MapPut("/{id:guid}", (Guid id, Entry value) =>
{
    if (!value.Valid()) return Results.BadRequest();
    if (!entries.TryGetValue(id, out var old)) return Results.NotFound();
    return entries.TryUpdate(id, value, old) ? Results.NoContent() : Results.Conflict();
});
group.MapDelete("/{id:guid}", (Guid id) => entries.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());
app.Run();

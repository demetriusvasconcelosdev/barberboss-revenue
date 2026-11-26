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
group.MapGet("/report", (DateOnly from) =>
{
    var days = Enumerable.Range(0,7).Select(offset => from.AddDays(offset));
    var rows = days.Select(day => new { day, total = entries.Values.Where(v => v.Date == day).Sum(v => v.Amount) }).ToList();
    var csv = "day,total\n" + string.Join("\n", rows.Select(r => FormattableString.Invariant($"{r.day:yyyy-MM-dd},{r.total}")));
    return Results.Text(csv + FormattableString.Invariant($"\nWeek,{rows.Sum(r => r.total)}\n"), "text/csv");
});
app.Run();

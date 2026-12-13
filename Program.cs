using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IRecords, MemoryRecords>();
var app = builder.Build();

app.MapRecords(app.Services.GetRequiredService<IRecords>());
app.Run();

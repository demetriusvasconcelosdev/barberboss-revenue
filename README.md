# BarberBoss pt I

Record barber revenue and export weekly totals.

## Run locally

Use .NET 10 and `dotnet run`. POST JSON to /revenue using the fields in Entry.cs. GET the collection or append a GUID for GET, PUT or DELETE. 

In-memory learning service. The shared ledger exports CSV via /revenue/report?from=2026-01-05. PDF and Excel exports are pending.

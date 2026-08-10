# FieldDispatch

A dispatch and work-order system for alarm monitoring and security companies.

**[Live demo](https://fielddispatch-production.up.railway.app)** — first load can take
~30s: the database is on Neon's free tier, which suspends the compute when idle and
wakes it up on the first connection.

## The problem

Small alarm monitoring companies mostly run dispatch through spreadsheets, phone calls,
and WhatsApp. Nobody has a clear view of which calls are unassigned, which technician is
overdue, or how long jobs actually take — and site-access details (gate code, a dog on
the property, an alternate contact) live in someone's head and get re-asked every visit.

FieldDispatch puts clients, technicians, and work orders in one place, with a dispatch
board built around how the work actually flows.

## What it does

- **Clients** — contact info, address, and site-access notes
- **Technicians** — roster with active/inactive status
- **Work orders** — service type, priority, status, assigned technician
- **Dispatch board** — assign, start, complete, or cancel a work order, with the
  client's access notes right there next to the job
- **Technician report** — average response time and execution time per technician

## A few decisions worth explaining

**Four status stages, not just open/closed.** A work order goes Aberta → Atribuída →
Em andamento → Concluída (plus Cancelada). Collapsing that into "open" hides *where*
time is lost — waiting for a free technician is a different problem than a technician
sitting on an assigned job, which is different again from the job itself taking a while.
Each transition gets its own timestamp so the report can tell these apart.

**Response time and execution time are two separate numbers.** Response time
(Atribuída → Iniciada) is about dispatch and staffing. Execution time (Iniciada →
Concluída) is about the job itself. A single blended "average resolution time" hides
which of the two is actually the bottleneck — and they call for different fixes.

**Site-access notes live on the dispatch board, not buried in the client's edit form.**
A technician who shows up without the gate code, or to an unexpectedly large dog, loses
time over something someone already knew. Putting it where the dispatcher is looking
when they send someone out is the whole point.

## Stack

- **.NET 10 / ASP.NET Core (Blazor Server)** — real-time interactive dispatch board
  without hand-written JavaScript
- **Entity Framework Core + Npgsql** — PostgreSQL access and migrations
- **PostgreSQL** — hosted on [Neon](https://neon.tech) (serverless, free tier)
- Deployed on Railway (free tier)

## Bugs worth mentioning

- **Priority sort was alphabetical, not by severity.** `Prioridade` is stored as a
  string column for readability in the DB, but `ORDER BY` on that column in SQL sorts
  the string — so "Alta" landed after "Baixa" in the queue. Fixed by sorting on the
  enum value in memory instead.
- **The technician report grouped one row per order, not per technician.** Grouping by
  the `Tecnico` navigation property under `AsNoTracking()` compares by reference, and
  EF Core materializes a fresh object per row with no tracking — so two orders for the
  same tech never matched. Fixed by grouping on `TecnicoId` instead.

## Project structure

```
src/
  FieldDispatch.Domain          Entities, enums, and business rules (no external dependencies)
  FieldDispatch.Infrastructure  DbContext, EF Core mappings, migrations, seed data
  FieldDispatch.Web             Blazor Server application (UI)
```

## Running locally

1. Create a PostgreSQL database (local, or a free branch on Neon).
2. Set the connection string via user-secrets (not committed to source control):

   ```bash
   cd src/FieldDispatch.Web
   dotnet user-secrets set "ConnectionStrings:FieldDispatchDb" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require"
   ```

3. Run the app — migrations are applied and the database is seeded with fictitious
   demo data automatically on first run:

   ```bash
   dotnet run --project src/FieldDispatch.Web
   ```

## Migrations

```bash
dotnet ef migrations add MigrationName \
  --project src/FieldDispatch.Infrastructure \
  --startup-project src/FieldDispatch.Web \
  --output-dir Data/Migrations
```

## Deploy

- **App**: Railway (free tier), reading `ConnectionStrings__FieldDispatchDb` as an
  environment variable.
- **Database**: Neon (serverless PostgreSQL, free tier).

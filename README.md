# FieldDispatch

A dispatch and work-order system for alarm monitoring and security companies.

**[Live demo](https://fielddispatch-production.up.railway.app)**

## The problem

Small and mid-sized alarm monitoring companies typically coordinate field technicians
through a mix of spreadsheets, phone calls, and WhatsApp messages. This works until it
doesn't: nobody has a single view of which service calls are still unassigned, which
technician is overdue, or how long jobs actually take. Site-access details — a gate
code, a dog on the property, an alternate contact — live in someone's head or a sticky
note, and get re-asked on every visit. And at the end of the month, there's no data to
answer a simple question: are we slow to dispatch, or slow to finish the job once a
technician is on site?

FieldDispatch centralizes clients, technicians, and work orders into one operational
view, with a dispatch board built around how the work actually flows, and a report that
separates *dispatch speed* from *field execution speed* — two different problems with
two different fixes.

## What it does

- **Clients** — contact info, address, and site-access notes
- **Technicians** — roster with active/inactive status
- **Work orders** — service type, priority, status, assigned technician
- **Dispatch board** — the operational hub: assign a technician, start, complete, or
  cancel a work order, with the client's access notes surfaced right where the
  dispatcher needs them
- **Technician performance report** — average response time and execution time per
  technician

## Domain decisions

A few choices in the data model exist because they mirror how dispatch actually works,
not just because they were convenient to build.

### Why four status stages instead of just "open / closed"

A work order moves through **Aberta → Atribuída → Em andamento → Concluída** (plus
**Cancelada** as an exit at any point before completion). A simpler open/closed model
would hide *where* time is actually being lost. An order can sit unassigned because no
technician is available; once assigned, it can sit again because the technician hasn't
started yet; once started, it's a different kind of wait — the job itself taking time.
Collapsing all of that into "open" erases the distinction between a staffing problem, a
scheduling problem, and a job-complexity problem. Four stages mean each transition gets
its own timestamp, and each timestamp answers a different operational question.

### Why response time and execution time are tracked separately

**Response time** (Atribuída → Iniciada) reflects dispatch and technician availability —
if it's high, the bottleneck is scheduling or staffing. **Execution time** (Iniciada →
Concluída) reflects how long the job itself takes on site — if it's high, the bottleneck
is job complexity, training, or tooling. A single blended "average resolution time"
metric conflates two causes with two different fixes into one number that tells
management nothing actionable. Splitting them lets a company tell, at a glance, whether
they need more technicians or better-prepared ones.

### Why site-access notes are a first-class field

A technician who shows up to a gated property without the code, or to a house with an
unexpectedly large dog, loses time and can end up in an unsafe situation — over
something that was almost certainly known and just never made it out of someone's head
or a sticky note. Client notes aren't buried in an edit form here; they're surfaced
directly on the dispatch board, next to the job, so whoever is sending a technician out
sees them without having to go looking.

## Stack

- **.NET 10 / ASP.NET Core (Blazor Server)** — server-rendered, real-time interactive
  dispatch board without hand-written JavaScript
- **Entity Framework Core + Npgsql** — PostgreSQL access and migrations
- **PostgreSQL** — hosted on [Neon](https://neon.tech) (serverless Postgres, free tier)
- Deployed on Railway / Render (free tier)

## Notable fixes

Two correctness bugs were found during manual testing before shipping. Documenting them
here because both are subtle EF Core gotchas that are easy to reintroduce, and neither
would necessarily show up without specifically exercising the affected screens.

### 1. Priority sort order was alphabetical, not by severity

`Prioridade` is persisted as a string column (`HasConversion<string>()`), a deliberate
choice so the database stays human-readable when queried directly. The dispatch board's
`ORDER BY Prioridade DESC`, however, ran in SQL — which sorts the *string* value
alphabetically: Urgente, Normal, Baixa, Alta. That silently sank "Alta" (High) priority
orders to the bottom of the queue, behind "Baixa" (Low). Fixed by materializing the
result set first and sorting in memory against the actual enum value, where severity
order is preserved.

### 2. Technician report grouped one row per order instead of per technician

The performance report grouped completed orders by the `Tecnico` navigation property
(`GroupBy(o => o.Tecnico)`). Under `AsNoTracking()`, EF Core has no identity map, so
each row's related entity is materialized as a distinct object instance — two orders
assigned to the same technician end up referencing two different `Tecnico` objects,
which compare unequal by reference. The grouping silently produced one group per order
instead of one per technician, so every technician appeared duplicated across several
single-order rows. Fixed by grouping on `TecnicoId` (a value type) instead of the
entity reference.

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

- **App**: Railway or Render (free tier), reading `ConnectionStrings__FieldDispatchDb`
  as an environment variable.
- **Database**: Neon (serverless PostgreSQL, free tier).

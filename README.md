# FieldDispatch

Sistema de despacho e ordens de serviço para empresas de monitoramento e alarme.
Projeto de portfólio — cadastro de clientes e técnicos, abertura e acompanhamento
de ordens de serviço, painel de despacho e relatório de desempenho por técnico.

## Stack

- .NET 10 / ASP.NET Core (Blazor Server)
- Entity Framework Core + Npgsql (PostgreSQL)
- PostgreSQL hospedado no [Neon](https://neon.tech)

## Estrutura

```
src/
  FieldDispatch.Domain          Entidades, enums e regras de negócio (sem dependências externas)
  FieldDispatch.Infrastructure  DbContext, mapeamentos EF Core, migrations, seed de dados
  FieldDispatch.Web             Aplicação Blazor Server (UI)
```

## Rodando localmente

1. Crie um banco PostgreSQL (local ou uma branch gratuita no Neon).
2. Configure a connection string via user-secrets (não é commitada):

   ```bash
   cd src/FieldDispatch.Web
   dotnet user-secrets set "ConnectionStrings:FieldDispatchDb" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require"
   ```

3. Rode a aplicação — as migrations são aplicadas e o banco é populado com dados
   fictícios automaticamente na primeira execução:

   ```bash
   dotnet run --project src/FieldDispatch.Web
   ```

## Migrations

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/FieldDispatch.Infrastructure \
  --startup-project src/FieldDispatch.Web \
  --output-dir Data/Migrations
```

## Deploy

- **App**: Railway ou Render (free tier), lendo `ConnectionStrings__FieldDispatchDb` como variável de ambiente.
- **Banco**: Neon (PostgreSQL serverless, free tier).

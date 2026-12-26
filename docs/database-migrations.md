# Database migrations (EF Core + Azure SQL + GitHub Actions)

## How it works

1. Developers change entities and/or `.sql` files and add an **EF Core migration** (source of truth, tracked in `__EFMigrationsHistory`).
2. **CI** (`CI-Dev.yml`) fails the build if the model changed without a migration, or if a `Scripts/**/*.sql` file changed without a new migration.
3. **CD** (`CD-Dev.yml`, job `migrate-database`) runs `dotnet ef database update` against the live Azure SQL database **before** the backend is deployed, using the dedicated migration identity. EF applies only pending migrations (tracked in `__EFMigrationsHistory`), so it is a no-op when up to date; the job is also skipped when no migration-related path changed.

The app never migrates itself (no `Database.Migrate()` at startup).

## Developer workflow

### Schema changes (entities)
```
dotnet ef migrations add <Name> --project App/IC.Infrastructure --startup-project App/IC.WebAPI
```

### Views / functions / procedures / triggers / seed data (`.sql`)
1. Add or edit `App/IC.Infrastructure/Persistence/Scripts/<Type>/<ObjectName>_<ObjectType>.sql`.
   - Use `CREATE OR ALTER ...` (views, functions, procedures, triggers) or `MERGE` / `IF NOT EXISTS` (seed data), so re-runs are safe.
   - Do not use `GO`.
2. Add a **new** migration that applies it (never edit old migrations):
   ```
   dotnet ef migrations add Alter_OpenIncidents_View --project App/IC.Infrastructure --startup-project App/IC.WebAPI
   ```
   ```csharp
   protected override void Up(MigrationBuilder migrationBuilder)
   {
       migrationBuilder.ApplySqlScript("Views/OpenIncidents_View.sql");
   }
   // Seed scripts: migrationBuilder.ApplySqlScript("Seed/Statuses_Seed.sql", wrapInExec: false);
   ```
   `using IC.Infrastructure.Persistence.Scripts;` provides `ApplySqlScript`.
3. Deleting an object: add a migration with `migrationBuilder.Sql("DROP VIEW IF EXISTS ...")` and remove the `.sql` file only after no migration references it.

CI fails if a `Scripts/**/*.sql` file changes without a new migration, or if the model changed without a migration.

### Test locally (before pushing)
- `docker compose up -d mssql`, then
  `$env:ConnectionStrings__IC="Server=localhost;Database=IncidentIQ;User Id=sa;Password=YourStrong@Passw0rd!;TrustServerCertificate=True"` and
  `dotnet ef database update --project App/IC.Infrastructure --startup-project App/IC.WebAPI`.

## One-time Azure / GitHub setup

Identities:
- **Migration identity** `pd-az-sql-migrate-westus-02` (GitHub Actions only).
- **App identity** (existing, used by the Container App).

1. **Federated credential** on the migration identity: Managed Identity > Federated credentials > GitHub Actions > organization `Paritosh30593`, repository `IncidentIQ`, entity type **Branch**, branch `main` (the same kind of credential the app/deploy identity uses).
2. **Azure SQL permissions.** Connect to the `incident-iq` database as an Entra admin. The migration identity needs `CONTROL` on both the current and history tables to change temporal system versioning; `db_ddladmin` alone is not sufficient. Granting it on the `dbo` and `rbac` schemas covers existing and future tables in those schemas. This is broad permission and must not be granted to the app identity.
   ```sql
   -- migration identity: schema changes and seed data
   IF DATABASE_PRINCIPAL_ID('pd-az-sql-migrate-westus-02') IS NULL
       CREATE USER [pd-az-sql-migrate-westus-02] FROM EXTERNAL PROVIDER;
   IF IS_ROLEMEMBER('db_ddladmin', 'pd-az-sql-migrate-westus-02') = 0
       ALTER ROLE db_ddladmin ADD MEMBER [pd-az-sql-migrate-westus-02];
   IF IS_ROLEMEMBER('db_datareader', 'pd-az-sql-migrate-westus-02') = 0
       ALTER ROLE db_datareader ADD MEMBER [pd-az-sql-migrate-westus-02];
   IF IS_ROLEMEMBER('db_datawriter', 'pd-az-sql-migrate-westus-02') = 0
       ALTER ROLE db_datawriter ADD MEMBER [pd-az-sql-migrate-westus-02];
   IF SCHEMA_ID('rbac') IS NULL
       EXEC('CREATE SCHEMA [rbac] AUTHORIZATION [dbo]');
   GRANT CONTROL ON SCHEMA::[dbo] TO [pd-az-sql-migrate-westus-02];
   GRANT CONTROL ON SCHEMA::[rbac] TO [pd-az-sql-migrate-westus-02];

   -- app identity: remove DDL/owner rights and keep data access only
   -- ALTER ROLE db_owner DROP MEMBER [pd-personal-projects-westus-02];   -- if currently a member
   ALTER ROLE db_datareader ADD MEMBER [pd-personal-projects-westus-02];
   ALTER ROLE db_datawriter ADD MEMBER [pd-personal-projects-westus-02];
   GRANT EXECUTE TO [pd-personal-projects-westus-02];
   ```
   The same statements, plus a verification query, are saved in [ManagedIdentity_Permissions.sql](../Backend/App/IC.Infrastructure/Persistence/Scripts/Publish/ManagedIdentity_Permissions.sql).

   For an existing installation, run the migration identity statements above before retrying the failed CD workflow. In particular, error 13538 on `ALTER TABLE ... SET (SYSTEM_VERSIONING = OFF)` indicates that the migration identity lacks the required permissions. EF will resume from the migrations recorded in `__EFMigrationsHistory`.
3. **Azure RBAC for the firewall rule**: grant the migration identity a role that can create/delete SQL server firewall rules (for example `SQL Security Manager`) scoped to the SQL server `pd-practice` only.
4. **GitHub**: set the repository variable `AZURE_MIGRATION_CLIENT_ID` to the migration identity's client ID. Optional `AZURE_SQL_RESOURCE_GROUP` if SQL is not in the same resource group as `ACR_RESOURCE_GROUP`.

## Safety and rollback
- Keep changes backward compatible (expand/contract): the previous container revision runs briefly against the new schema.
- Roll forward with a new migration; for disasters use Azure SQL point-in-time restore. `Down()` is not run by pipelines.
- Migrations run serialized (`concurrency: db-migrate`) and a failure stops the app deployment.


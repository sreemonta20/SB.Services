# Database setup (EF Core code-first + one SQL file per service)

Updated 22 Dec 2026 (Arabic localization). Applies to **SBERP.HumanResources** and **SBERP.Security**. Target server: SQL Server 2016 or later (the scripts avoid `CREATE OR ALTER`, `STRING_AGG` and other 2017+ syntax).

## 1. Where everything is

| What | HumanResources | Security |
|---|---|---|
| Tables, columns, indexes, keys | Entity classes + `Persistence\HumanResourcesDBContext.cs` | Entity classes + `Persistence\SecurityDBContext.cs` |
| Seed data (lookups, menus, roles, starter rows) | `HasData` in the DbContext | `HasData` in the DbContext |
| Arabic seed text | `Persistence\Seed\ArabicSeedText.cs` | `Persistence\Seed\ArabicMenuText.cs` |
| Procedures, functions, triggers, views | `Persistence\Sql\HumanResourcesDB.sql` | `Persistence\Sql\SecurityDB.sql` |
| Loader | `Persistence\SqlScriptHelper.cs` | `Persistence\SqlScriptHelper.cs` |

The `.sql` files are embedded in the assembly (`<EmbeddedResource Include="Persistence\Sql\*.sql" />` in the `.csproj`). Each file is **idempotent**: every object is dropped if it exists and created again, and any data statements are guarded, so the file can be run any number of times.

## 2. How the SQL file gets applied

`SqlScriptHelper.ApplyAll(migrationBuilder)` queues every embedded `Persistence\Sql\*.sql` file onto a migration. EF Core splits the script on `GO`.

**Rule: only the newest migration calls `ApplyAll`.** When you add a migration, move the call into the new one and leave a comment in the old one:

```csharp
// SqlScriptHelper.ApplyAll moved to 20261222171425_AddArabicLocalization (newest migration).
```

Why: EF runs each migration only once. A fresh database runs every migration in order, so the SQL must run last, after all tables exist; an existing database runs only the new migration, which must bring the SQL objects up to date. Today the call is in:

- HR: `Migrations\20261222171425_AddArabicLocalization.cs`
- Security: `Migrations\20261222171442_AddArabicLocalization.cs`

## 3. Commands

```powershell
# from the solution folder
dotnet ef migrations add <Name> --project SBERP.HumanResources --startup-project SBERP.HumanResources
dotnet ef database update      --project SBERP.HumanResources --startup-project SBERP.HumanResources
dotnet ef migrations has-pending-model-changes --project SBERP.HumanResources --startup-project SBERP.HumanResources
```

(Same with `SBERP.Security`.) In Visual Studio: `Add-Migration <Name>` / `Update-Database` with the matching default project.

## 4. Changing only SQL objects (no schema change)

Edit the `.sql` file. To apply it to a database without a migration:

```powershell
sqlcmd -S <server> -E -I -b -f 65001 -d <database> -i SBERP.HumanResources\Persistence\Sql\HumanResourcesDB.sql
```

- `-I` turns on QUOTED_IDENTIFIER (needed: some tables have filtered indexes).
- `-f 65001` reads the file as UTF-8 (needed for Arabic text).
- `-b` stops with a non-zero exit code on the first error.

For a release, add an empty migration that calls `ApplyAll` (and move the call as in section 2), so every environment gets the new objects with `database update`.

## 5. Rules for changing objects

- **Audit triggers** copy rows into the `*Log` tables with explicit column lists. When you add a column to a table that has a log table, add it to the log entity and to the trigger.
- **Seed data:**
  - System lookups and menus are seeded with `HasData`. Changing a value there makes EF generate an `UpdateData` that overwrites the row.
  - Rows customers can edit (company, departments, shifts and so on) must be changed with **guarded SQL** in the migration. For example, fill only while the column is NULL, so customer edits are kept. Remove any `UpdateData` EF generates for those rows.
- **Arabic (from Dec 2026):**
  - Every display name has an Arabic twin column (`NameAr`, `TitleAr`, `DescriptionAr`, `FullNameAr`, `RoleNameAr`, …). The twin is optional and is never required.
  - Procedures that list or search take `@Lang NVARCHAR(10) = N'en'`. They return both the English and Arabic columns, search both, and sort by `COALESCE(NULLIF(<Ar>, N''), <English>)` when `@Lang = N'ar'`.
  - Procedures that return a message also return a `MessageCode` column. The services translate the code using `Resources\Messages.resx` (English) and `Resources\Messages.ar.resx` (Arabic).
  - Search and parameter columns that can hold Arabic must be `NVARCHAR`, and literals must be `N'…'`.
  - `Employees.SearchText` holds a normalised form of the English and Arabic names, the employee code and the e-mail, for searching Arabic with or without vowel marks. The service fills it on every employee save.
  - Every lookup seeded with `HasData` must have Arabic text in `ArabicSeedText.cs` or `ArabicMenuText.cs`. The model throws at startup if one is missing.

## 6. Checking a change

1. Build with 0 errors. `has-pending-model-changes` must report none.
2. Upgrade test: restore a copy of the live database under another name, then run `database update` on the copy.
3. Fresh test: create an empty database and run `database update` on it.
4. The two databases must have the same objects and seed rows.
5. Run the unit tests (`dotnet test SBERP.Services.Tests`). Run `e2e_biometric.py` against test databases.

**Never test against the live `HumanResourcesDB` / `SecurityDB` databases.**

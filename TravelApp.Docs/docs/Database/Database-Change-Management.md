# Database Change Management

The application uses Azure SQL / MSSQL. T-SQL scripts are the sole schema source of truth; EF Core maps to the database. No EF migration history, model snapshots, generated migrations, automatic schema creation or migration commands. The canonical target context `ApplicationDbContext` lives in Infrastructure; inspect the actual solution location before edits.

## Initial setup versus deployed databases

Initial, unapplied scripts may be edited directly. Preserve all previously applied scripts and add new ordered change scripts for deployed databases. Follow [SQL Script Organisation and DbUp](SQL-Script-Organisation-and-DbUp.md). The following backup-first procedure applies to existing databases and risky data changes.

## Step 1. Back up the target database

Follow [Database Backup Flow](Database-Backup-and-Recovery.md). Confirm the server, database and environment. For existing databases, wait until the copy is ONLINE before applying schema or risky data changes. A new empty database does not need a pre-change backup. Do not touch production without approval.

## Step 2. Plan and review the T-SQL change

Identify affected tables, fields, constraints, indexes, data cleanup/backfill, compatibility, impact, rollout and rollback. Save the SQL in the repository's reviewed script location; if no convention exists, agree on it before implementing. Give scripts descriptive ordered names and record execution per environment. Do not silently overwrite scripts that were already deployed. For a new unreleased baseline, update the baseline scripts. Inspect ERD/RDS diagrams and plan updates. Prepare validation queries and a rollback or recovery strategy before execution. Use a database transaction for related DDL/DML only where supported and appropriate; avoid long locks and test risky changes on a copy.

## Step 3. Write the T-SQL change script

### If you are creating a new table

Follow these sub-steps in order so each constraint type is easy to review.

1. Create the table with columns and data types only.
2. Add `NULL` / `NOT NULL` column constraints.
3. Add the primary key.
4. Add foreign keys.
5. Add default constraints.
6. Add indexes if needed.

Example:

```sql
-- Step 1 Create table with columns and data types
CREATE TABLE dbo.<Table>
(
    <Column1> INT,
    <Column2> NVARCHAR(100),
    CreatedDate DATETIME
);

-- Step 2 Add NULL / NOT NULL constraints
ALTER TABLE dbo.<Table> ALTER COLUMN <Column1> INT NOT NULL;
ALTER TABLE dbo.<Table> ALTER COLUMN <Column2> NVARCHAR(100) NOT NULL;

-- Step 3 Add primary key
ALTER TABLE dbo.<Table>
ADD CONSTRAINT PK_<Table> PRIMARY KEY CLUSTERED (<Column1>);

-- Step 4 Add foreign key
ALTER TABLE dbo.<Table>
ADD CONSTRAINT FK_<Table>_<RefTable>_<Column>
FOREIGN KEY (<Column>) REFERENCES dbo.<RefTable>(<RefColumn>);

-- Step 5 Add default constraint
ALTER TABLE dbo.<Table>
ADD CONSTRAINT DF_<Table>_CreatedDate DEFAULT GETUTCDATE() FOR CreatedDate;
```

### If you are modifying an existing table

Follow these sub-steps in order.

1. Identify whether the change is safe for existing data.
2. Prepare any data-fix or backfill SQL before altering constraints.
3. Apply the schema change in small, reviewable statements.
4. Re-check keys, indexes, defaults, and foreign keys affected by the change.
5. Validate the result with targeted `SELECT` statements before leaving SSMS.

---

## Step 4. Apply and verify SQL first

In SSMS, connect to the intended database, verify `DB_NAME()` and server, review the script and apply it. Check actual schema, types, nullability, keys, constraints, indexes and data with targeted queries. Record the applied script/version and result. Stop on error; do not proceed with dependent code until state is understood.

## Step 5. Align EF Core and application code

Update Infrastructure persistence entities, `ApplicationDbContext`/`OnModelCreating` or entity configuration classes, key generation, requiredness, lengths, precision, defaults and relationships to match SQL. Update affected repositories, Data/Request contracts, converters, handlers, tests and diagrams only as required. Domain remains independent. EF does not automatically discover external schema changes from the running database. No `dotnet ef` migration commands, model snapshots or startup migration.

## Step 6. Test in Dev

Build, run relevant unit and SQL integration tests on an isolated matching schema. Exercise queries, projections, writes, generated values, constraints, rollback and UI/API flows. Verify no incompatible change to the currently deployed app, or plan downtime/expand-contract rollout.

## Step 7. Release to Production

Review PR and reviewed SQL, confirm target identity and backup, obtain authorization, apply SQL first in the compatible deployment window, verify schema/data and deploy the matching build. For breaking changes coordinate maintenance or an additive rollout; never leave incompatible binaries serving requests. Check health and logs and document actual script execution. If a change fails, stop and follow the reviewed rollback/recovery plan; a database copy is not a live undo mechanism and may not contain subsequent writes.

## Retiring existing EF migration artifacts

Audit migration files, snapshot, startup/pipeline calls, tooling and deployed databases before removing them from code. Preserve the actual schema and data. Remove obsolete EF migration artifacts/configuration in a dedicated reviewed change. Existing `__EFMigrationsHistory` tables can be removed only after confirming no application/tool uses them, via a reviewed T-SQL script and backup; do not drop them automatically as part of documentation cleanup. New databases are provisioned by SQL scripts. Historical source control remains the audit record.

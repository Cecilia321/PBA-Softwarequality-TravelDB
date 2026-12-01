# SQL and Schema Standards

## Database philosophy

Use MSSQL / Azure SQL and T-SQL as the authoritative schema and data-change mechanism. EF Core maps to the existing database; use its LINQ queries, materialization, relationship management and internal change tracking. Keep persistence entities separate from Domain models. Do not use EF migrations, model snapshots, migration history, `Database.Migrate`, or `EnsureCreated` for schema deployment. Maintain version-controlled reviewed SQL scripts, not ad hoc undocumented production edits.

## Business logic

Do not put business logic in SQL.

Good database responsibilities:

- primary keys
- foreign keys
- not null constraints
- unique constraints
- default constraints
- indexes
- referential integrity
- persistence structure

Bad database responsibilities:

- deciding whether a record can be published
- deciding whether a user can approve something
- building domain workflows
- replacing handler logic
- hiding business rules in triggers

## Table creation pattern

Prefer separating table creation from constraints.

Good:

```sql
CREATE TABLE dbo.Record
(
    RecordId INT,
    RecordName NVARCHAR(200),
    RecordDescription NVARCHAR(MAX),
    CreatedDate DATETIME2
);

ALTER TABLE dbo.Record
ALTER COLUMN RecordId INT NOT NULL;

ALTER TABLE dbo.Record
ALTER COLUMN RecordName NVARCHAR(200) NOT NULL;

ALTER TABLE dbo.Record
ALTER COLUMN CreatedDate DATETIME2 NOT NULL;

ALTER TABLE dbo.Record
ADD CONSTRAINT PK_Record PRIMARY KEY CLUSTERED (RecordId);

ALTER TABLE dbo.Record
ADD CONSTRAINT DF_Record_CreatedDate
DEFAULT SYSUTCDATETIME() FOR CreatedDate;
```

This makes the schema easier to review and troubleshoot.

## Foreign keys

Name foreign keys clearly.

Good:

```sql
ALTER TABLE dbo.RecordNote
ADD CONSTRAINT FK_RecordNote_Record_RecordId
FOREIGN KEY (RecordId) REFERENCES dbo.Record(RecordId);
```

Avoid generated or unclear names when writing scripts manually.

## Default constraints

Name default constraints clearly.

Good:

```sql
ALTER TABLE dbo.Record
ADD CONSTRAINT DF_Record_CreatedDate
DEFAULT SYSUTCDATETIME() FOR CreatedDate;
```

## Normalization

Aim for at least 3NF.

Prefer BCNF when practical and when it does not harm performance unnecessarily.

Do not over-normalize into a structure that becomes harder to use without meaningful benefit.

## SQL script comments

Use comments to explain why a risky operation exists.

Good:

```sql
-- Required because existing imported records have missing descriptions.
-- The application treats NULL descriptions as invalid after this change.
UPDATE dbo.Record
SET RecordDescription = ''
WHERE RecordDescription IS NULL;
```

Avoid comments that only narrate syntax.

Bad:

```sql
-- Update the record table
UPDATE dbo.Record
SET RecordDescription = ''
WHERE RecordDescription IS NULL;
```


Follow [Database Change Flow](Database-Change-Management.md) for deployment. Examples are illustrative; confirm actual application identifiers and types.

## Script writing

Keep T-SQL focused, readable, schema-qualified and explicitly ordered. Do not add unnecessary existence checks or boilerplate to one-time scripts with known preconditions. Use defensive checks only for justified safety, compatibility or intentionally repeatable operations. Separate table creation, constraints and other database objects into ordered scripts; see [SQL Script Organisation and DbUp](SQL-Script-Organisation-and-DbUp.md).

# SQL Script Organisation and DbUp

## Responsibilities and ordering

Keep scripts in version control. Group them by responsibility and use stable zero-padded numerical prefixes on folders and files so execution order is explicit. The following is illustrative; create only categories that are needed. Adjust ordering to actual dependencies (for example, functions required by a view or constraint must exist before that dependent object).

```text
Scripts/
├── 01_Tables/
│   ├── 001_CreateTable_Record.sql
│   └── 002_CreateTable_RecordNote.sql
├── 02_Constraints/
│   ├── 001_Nullability.sql
│   ├── 002_PrimaryKeys.sql
│   ├── 003_ForeignKeys.sql
│   ├── 004_UniqueConstraints.sql
│   ├── 005_CheckConstraints.sql
│   └── 006_DefaultConstraints.sql
├── 03_StoredProcedures/
├── 04_StoredFunctions/
├── 05_Views/
├── 06_Indexes/
├── 07_Triggers/
├── 08_SeedData/
└── 09_Changes/
```

Use one focused table creation script per table. Keep nullability, keys and other constraints in separate category scripts. Separate functions, views, indexes, procedures, triggers and seed data from table creation, with descriptive names. Keep seed/reference data distinct from test data. Do not introduce SQL business workflows. The database owns persistence and integrity; C# owns business logic. Object categories and ordering are examples, not a required physical layout. For dependent objects, choose prefixes that satisfy actual prerequisites, not the illustrative order blindly.

## Clean SQL and execution

Write straightforward T-SQL for known preconditions. Do not wrap each one-time CREATE or ALTER in unnecessary IF EXISTS/IF NOT EXISTS checks, or silently skip a broken prerequisite. A safety guard is appropriate for a destructive operation, an explicitly repeatable script or a known environment compatibility requirement. Document why. Fail clearly on unexpected errors. Use explicit names and schema qualification. See [SQL and Schema Standards](SQL-and-Schema-Standards.md).

## Initial setup versus deployed databases

- Initial, unapplied database setup: existing scripts can be modified directly, provided they have not been executed in any database whose history must be retained. Rebuild disposable test databases when necessary.
- Already deployed database: preserve previously applied script contents and identifiers. Add new ordered change scripts for ALTER, data backfill, constraint or object changes. Do not edit or rename previously applied scripts. Verify the current baseline, dependencies, compatibility and backup/recovery plan.

## Manual execution or DbUp

Manual SSMS execution and DbUp are both supported. Use the same reviewed, version-controlled scripts and explicitly verify the target and sequence. For manual deployment, record what ran and its outcome. DbUp can discover scripts, order them by configured script names (alphabetical by default), and journal successful executions to avoid reapplying one-time scripts. Confirm the actual script provider, fully qualified script names, ordering/group configuration, journal and transaction strategy; folder prefixes alone are not proof of ordering. Use stable unique identifiers. Do not mix manual execution and DbUp on a deployed database without reconciling the recorded history; never blindly mark scripts as applied. Verify failed or partially applied scripts before retrying. Test both clean setup and upgrades when relevant. Keep migration of SQL schema independent of EF Core migrations, which are not used. No Docker-based setup application or specific runner implementation is mandated.

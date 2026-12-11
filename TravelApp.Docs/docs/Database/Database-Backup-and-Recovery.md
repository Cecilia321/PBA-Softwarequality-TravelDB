# Database Backup and Recovery

Use this guide before changing an existing database.

## Step 1. Open a new query window in SSMS

Inside the query window, make sure you are connected to the correct SQL Server.

Before running the backup query, switch the context to `master` instead of the application database.

---

## Step 2. Prepare the backup query

Update the date and time values in the backup name before you run it.

* replace `20260211` with today in `YYYYMMDD` format
* replace `1502` with the current time in `HHmm` format
* replace `<source-server>` with the source server name
* replace `<source-database>` with the source database name
* replace `<backup-database-name>` with the new backup database name you want to create

Example:

```sql
-- View the current databases
SELECT name
FROM sys.databases
ORDER BY name;
GO

-- Replace the date and time before you run this
CREATE DATABASE [<backup-database-name>-backup-20260211-1502]
AS COPY OF [<source-server>].[<source-database>];
GO

-- Check the status of the new backup database
SELECT name, state, state_desc
FROM sys.databases
WHERE name = '<backup-database-name>-backup-20260211-1502';
GO
```

If you are taking a backup from another environment, change the source server and source database values accordingly.

---

## Step 3. Run the backup query in `master`

Execute the query while your query window is using `master`.

Do not continue until the backup database has been created.

---

## Step 4. Wait until the backup status is `ONLINE`

Run the status query again if needed.

```sql
-- Check the status of the new backup database
SELECT name, state, state_desc
FROM sys.databases
WHERE name = '<backup-database-name>-backup-20260211-1502';
GO
```

Only continue when `state_desc` is `ONLINE`.

---

## Step 5. Confirm the new backup exists

List the databases again and confirm the new backup database name is visible.

```sql
SELECT name
FROM sys.databases
ORDER BY name;
GO
```

---

## Step 6. Drop the previous backup

After the new backup is online and verified, remove the old backup only if authorized and consistent with retention and recovery requirements. A database copy is not a replacement for configured Azure backup retention or point-in-time restore.

1. Uncomment the `DROP DATABASE` statement.
2. Replace `TheOldDate` and `TheOldTime` with the values from the old backup name.
3. Run only the drop statement.

```sql
-- DROP DATABASE [<backup-database-name>-backup-TheOldDate-TheOldTime];
-- GO
```

Make sure you are dropping the old backup database and not the current source database.

## SQL Server (self-managed) alternative

The copy commands above apply to Azure SQL Database. For a self-managed SQL Server use an authorized backup location writable by the SQL Server service account, a unique file name, and the organization's retention and restore process. Example:

```sql
BACKUP DATABASE [<database-name>]
TO DISK = N'<approved-backup-path>'
WITH COPY_ONLY, CHECKSUM, STATS = 10;

RESTORE VERIFYONLY
FROM DISK = N'<approved-backup-path>'
WITH CHECKSUM;
```

Verification is not a substitute for a test restore. Azure SQL Database also provides automated backups and point-in-time restore; confirm retention and recovery requirements. Do not drop a previous recovery copy without authorization and an approved retention decision.

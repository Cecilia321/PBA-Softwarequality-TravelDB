# Database Copy: Production to Dev

Before copying production data, confirm authorization, environment isolation, data access requirements and the need for masking or minimization. Do not allow production identities or secrets to remain enabled in Dev. Verify target connection strings, users, permissions and integrations before using the copy; do not run Dev jobs that target production services. The following procedure uses example database/server names: replace them with the intended environment values.

Below you get a concrete how-to with SSMS 22 and T-SQL, including what to do if errors occur.

I assume:

* Source server: `<source-server>.database.windows.net`
* Target server: `<target-server>.database.windows.net`
* You want to **copy the source database to the target server as a new database**, test it, and possibly later let it replace the old database in the target environment.

> **Important:** The entire copy happens on the Azure side. The source database is not affected; it is only read.

---

## 1. Preparation (what you need ready)

1. **Log in to both servers**

   Preferably use the **server administrator login** you created in Azure, or a Microsoft Entra ID administrator, with permission to create databases on both servers.
2. **Know the database names**

   * The source database, for example `AppDB-prod` - you will find the exact name shortly.
   * The target database, for example `AppDB-dev`.

---

## 2. Connect to the servers with SSMS 22

1. Start **SQL Server Management Studio 22**.
2. In the **Connect to Server** dialog:
   * Server type: `Database Engine`
   * Server name: `<target-server>.database.windows.net`
   * Authentication: typically `SQL Server Authentication`
     * Login: your SQL admin login
     * Password: your password
   * Click **Connect**.
3. Repeat for the **source server**:
   * Server name: `<source-server>.database.windows.net`
   * Use an authorized identity appropriate to the source and target. Verify the cross-server copy authentication requirements; do not reuse production credentials unnecessarily.

### Firewall error?

If you get an error like:

* `Cannot open server '<servername>' requested by the login. Client with IP address 'x.x.x.x' is not allowed to access the server...`

Then:

1. In the error popup in SSMS, there may be a **Sign in** or **Configure firewall** button - use it and create a rule that allows your IP.
2. Alternatively, go to the **Azure Portal** -> find the **SQL server** -> **Networking / Firewalls** -> add your client IP.

When you can connect to both servers, you are ready.

---

## 3. Find the correct database names

In SSMS:

1. In Object Explorer on the left, under the **source server**:
   * The **Databases** folder -> here you will see a database named something like `AppDB-prod` (use the exact name).
2. Under the **target server**:
   * The **Databases** folder -> here you will see your current target database, for example `AppDB-dev`.

Note:

* `SourceDatabaseName` = the name of the source database
* `TargetDatabaseName` = the name of the existing target database
* `NewTargetDatabaseName` = the **new** name you want to give the copy, for example:
  * `AppDB-dev-20260210` or similar

---

## 4. Create a copy of the source database on the target server

### 4.1. Open a query on the target server's `master` database

1. In Object Explorer, right-click the **target server** (`<target-server>.database.windows.net`).
2. Select **New Query**.
3. In the dropdown at the top of the query window, where a database name is shown, select **`master`**.

Now everything you type runs on the target server's `master`.

### 4.2. T-SQL: CREATE DATABASE AS COPY OF

Use this template:

```sql
-- Run on the TARGET server, in the master database

CREATE DATABASE [NewTargetDatabaseName]
AS COPY OF [SourceServerName].[SourceDatabaseName];
```

* `SourceServerName` = **only** the server name without `.database.windows.net`.

If, for example:

* Source database = `AppDB-prod`
* You want to name the new target database = `AppDB-dev-20260210`

then it becomes:

```sql
CREATE DATABASE [AppDB-dev-20260210]
AS COPY OF [<source-server>].[AppDB-prod];
```

Click **Execute** (F5).

#### What happens then?

* The command creates a **new database on the target server** that is a copy of the source.
* It returns fairly quickly, but the actual copy can take some time depending on the size.

---

## 5. Monitor the copy status

In the same query window (target server, `master`):

```sql
-- Check the status of the new database
SELECT name, state, state_desc
FROM sys.databases
WHERE name = 'AppDB-dev-20260210';
GO
```

**Interpretation:**

* When `state_desc` = `ONLINE` in `sys.databases`, the database is ready.

---

## 6. Use the new database in the target environment

When the copy is `ONLINE`, you have a full copy of the source database on the target server.

You now have two options:

### 6.1. Easy solution: change the connection string in the target environment

If your application (web, API, etc.) uses a connection string with a database name, then:

* Change from, for example:
  * `Initial Catalog=AppDB-dev;`
* To:
  * `Initial Catalog=AppDB-dev-20260210;`

Advantages:

* No further T-SQL.
* You can keep the old database as a backup until you are completely comfortable.

### 6.2. Alternative: let the new database take over the name

If you want the new database to **have the same name** as the old one (for example `AppDB-dev`):

1. **Stop all applications** that use the database (websites, function apps, jobs, etc.).
2. On the **target server**, open a new query window (or use the same one) and run this in `master`:
   Assume:

   * Old database: `AppDB-dev`
   * New copy: `AppDB-dev-20260210`

   ```sql
   -- (0) See the names of the databases you have
   SELECT name
   FROM sys.databases
   ORDER BY name;
   GO

   -- (1) Rename the old one so you have a backup
   ALTER DATABASE [AppDB-dev]
   MODIFY NAME = [AppDB-dev-old];
   GO

   -- (2) Rename the new copy to the "real" name
   ALTER DATABASE [AppDB-dev-20260210]
   MODIFY NAME = [AppDB-dev];
   GO


   -- (4) See the list again
   SELECT name
   FROM sys.databases
   ORDER BY name;
   GO
   ```
3. Start your applications again.

   Connection strings that pointed to `AppDB-dev` now work against the new copy.
4. When you are completely comfortable, you can delete the old backup database, or keep it until you are certain you no longer need it.

   ```sql
   DROP DATABASE [AppDB-dev-old];
   ```

---

## 7. Add roles: IMPORTANT

You now need to update database roles for the new target database.

If you make a copy of the production database as described above, all roles are copied from the source environment to the target database. That means the application, managed identity, or service principal used in the target environment may **not** have access to data through the connection string used there. The relevant identity therefore needs access to both read and write operations in the new copied database.

If you do not have access to do this yourself, you must be assigned a role with permissions such as SQL Server administrator or Microsoft Entra ID administrator on the relevant SQL servers. These permissions are typically managed through your organization's normal access process or directly in the Azure Portal under SQL Server -> `Settings` -> `Microsoft Entra ID` -> `Set admin`.

You must now give the target environment's application identity access to the new copied database.

### Assign the target identity and remove inappropriate access

1. In SSMS connect to the copied database, not the source. Expand Security > Users; create or map the authorized target identity if needed.
2. Under Security > Roles > Database Roles open the applicable role properties, review members, and remove production identities from the copied environment where authorized.
3. Add the target identity to the required least-privilege role(s). `db_datareader` and `db_datawriter` are examples only; prefer narrower grants where possible. Check all memberships and explicit grants, not just these roles.
4. Test the application using its actual target identity; validate read/write access only as needed. Mask or minimize copied data before enabling developer access. Confirm that no target service points to production and no production identity can access the copy unnecessarily.

Example SQL for an authorized administrator, with placeholders replaced after review:

```sql
-- Run in the copied database only; create the user if absent and supported.
CREATE USER [<target-managed-identity>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<target-managed-identity>];
-- Add write permissions only when needed.
ALTER ROLE db_datawriter ADD MEMBER [<target-managed-identity>];
```

Cross-server copy permissions and identity requirements vary; consult [Azure SQL database copy](https://learn.microsoft.com/en-us/azure/azure-sql/database/database-copy) before executing. Do not reuse production credentials just for convenience.

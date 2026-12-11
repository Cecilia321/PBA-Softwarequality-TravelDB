# Azure DevOps and CI/CD

This is a reusable Azure DevOps workflow. Verify actual branch names, pipelines, artifact storage and environments before editing; the names below are examples.

## Azure DevOps & CI/CD

### Azure DevOps Setup

 **Version Control** :

* Azure DevOps Git
* Git repository with branch protection

 **Branch Strategy** :

* **Production branch (e.g. main)** : Production environment (protected, PR required)
* **Staging branch (e.g. develop)** : Staging environment
* Direct commits to production branch **not allowed**
* All changes flow through staging branch → production branch via Pull Request

### Environments

**Staging Environment** (Staging branch (e.g. develop)):

* Azure Web App for staging branch
* Automatic deployment on staging branch changes
* Uses staging connection string

**Production Environment** (Production branch (e.g. main)):

* Azure Web App for production branch
* Deployment via approved PR from staging branch
* Uses production connection string

 **Database** :

* Hosted on Azure SQL Database
* Separate databases for development, staging and production

### Connection String Management

Configuration is environment-specific. Use the [Configuration Values Guide](Configuration-and-Environment-Management.md) for User Secrets, Azure App Settings and Key Vault. The release selects the appropriate environment; do not put secrets into source control or logs. Confirm the actual Azure variable names, host and database before deployment.

### Build Pipeline

 **Trigger** :

* Runs on Pull Request to staging branch or production branch
* Runs on Commit to staging branch or production branch

**Build and quality verification** (adapt to the actual Azure DevOps configuration):

1. Restore the repository, prepare the configured .NET SDK and supported Angular 22 Node version, restore NuGet and use `npm ci` for frontend dependencies.
2. Prepare SonarQube/SonarCloud analysis using the approved Azure DevOps integration. Run the backend build inside the scanner's analysis lifecycle. Run risk-selected unit tests and collect coverage in a format supported by the configured scanner. Complete analysis after the relevant build and reports are available; evaluate the configured quality gate. Use .NET analyzers and frontend lint/static checks as appropriate. Do not introduce arbitrary coverage targets.
3. Provision an isolated, temporary SQL Server Docker container for SQL-dependent integration/API tests, using the supported image, CI-only credentials and health/readiness checks. Apply the reviewed, ordered SQL scripts using the configured manual/script runner or DbUp, load deterministic test data and verify schema readiness. Never target a production or shared development database. Do not mandate Docker for application hosting.
4. Run relevant SQL/EF and API integration tests; start the API against the isolated CI database when real HTTP tests are needed. Wait for readiness, run Postman/Newman collections where maintained, and publish results. Use approved controlled external dependencies or document limitations.
5. Verify or regenerate Angular clients from the matching build/test API OpenAPI JSON before frontend compilation. Detect stale committed output or regenerate reproducibly; fail on generation errors. Use the actual configured `npm run update-openapi` workflow or matching spec artifact. Run selected Vitest/component tests and production Angular build; start the frontend and API for selected Playwright journeys, with browser dependencies and isolated test data. Schedule costly non-functional and acceptance evidence when justified.
6. Publish test results, meaningful coverage, scanner results and safe diagnostics even on failure. Always clean up the temporary database, API and browser/frontend processes when the job ends. Required checks and configured gates must pass before a deployable artifact is published/promoted; report blocked or excluded verification.
7. Publish the API host and Angular browser assets as immutable, versioned deployment artifact(s) with reviewed SQL changes. Identify output from the actual workspace. Package Angular into the API static web root for one Web App (SPA fallback must exclude API and missing assets), or use separate artifacts for independent hosting. Release consumes the exact successful artifact rather than rebuilding.

The sequence is high-level; jobs may run independently when dependencies permit. Configure Azure DevOps build validation and release triggers/approvals for the actual repository. The exact scanner hosting, task versions, agent, runner and quality gate are project decisions. See [Requirements and Test Analysis](../Testing/Requirements-and-Test-Analysis.md).

**Release steps**

1. Deploy only a successful reviewed build. Download the exact versioned artifact; do not rebuild in production.
2. Verify target environment, database backup, required reviewed SQL scripts and compatibility with currently deployed code. Apply approved SQL in the planned order.
3. Deploy API and Angular assets to the intended Azure Web App(s). Use environment-specific backend settings; any frontend runtime configuration is public. For separate origins, configure explicit CORS and the correct API URL. Prefer same-origin `/api` when possible.
4. Verify the API health endpoint, client root and deep-link routes, authentication, one key API flow, diagnostics and the absence of accidental production connections in non-production.
5. Retain the preceding artifact and documented rollback plan. SQL rollback is separate from binary rollback and must account for data written since the release.

### Pipeline Separation

 **Staging branch (e.g. develop)** :

* Own build pipeline
* Own release pipeline
* Deploys to Staging Web App
* Uses staging database connection

 **Production branch (e.g. main)** :

* Own build pipeline
* Own release pipeline
* Deploys to Production Web App
* Uses production database connection

 **Benefits** :

* Clear separation between environments
* Independent deployment cycles
* Production protected by PR requirement
* Staging always reflects latest staging changes

---


## Database changes in releases

Follow [Database Change Flow](../Database/Database-Change-Management.md). Version and review SQL scripts alongside the application change. Apply compatible SQL before deploying dependent binaries; for breaking changes plan a coordinated maintenance window or additive rollout. No EF migrations run at startup or in pipelines. Validate the environment, health endpoint and logs after release. Never automatically deploy a failed build or expose secrets in build logs.

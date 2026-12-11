# Development Workflow

## Daily development workflow

Work in a feature branch. Read the relevant architecture and development standard, trace the affected use case end to end, review the requirements and affected product risks, derive and document test cases before writing tests, then make focused changes and test locally. Follow [Requirements and Test Analysis](../Testing/Requirements-and-Test-Analysis.md) whenever requirements are added, changed or discovered in code. For API contract changes, update OpenAPI metadata, regenerate clients through `npm run update-openapi` with the API running and update consumers; use Scalar to inspect the documented API. Use SSMS for reviewed T-SQL changes before aligning EF mappings; use Postman for API checks and Visual Studio for development. Run focused tests/build and document limitations. Submit a reviewed PR to staging branch and promote through the documented pipeline. Review readability, layer responsibilities, contract boundaries, error handling, meaningful tests, XML docs and maintainability. Challenge unnecessary patterns and abstractions.

## Development Tools

### Primary Tools

 **IDE** :

* **Visual Studio 2026** : Primary development environment
* **Visual Studio 2022** : Available for specific scenarios like Azure remote debugging

 **Database Management** :

* **SQL Server Management Studio 22 (SSMS 22)** : All database work
* Prefer T-SQL over UI operations

 **API Testing** :

* **Postman** : API endpoint testing and validation

 **Network Analysis** :

* **Wireshark** : Network traffic analysis when needed

### Visual Studio Usage

 **Why Visual Studio 2022 & 2026** :

* Use Visual Studio 2026 for daily development and newer tooling
* Use Visual Studio 2022 for scenarios where it works better, such as attaching to Azure Web Apps for remote debugging
* Both versions installed and ready

 **Remote Debugging** :

* Use Visual Studio 2022 for attaching to Azure Web Apps
* Required for debugging staging/production issues
* Follow Azure remote debugging setup process

### Development Workflow

 **Daily Development** :

1. Work in Visual Studio 2026 on feature branch
2. Test locally with local connection string
3. Use Scalar and Postman to inspect and verify API endpoints. With the API running, run `npm run update-openapi` from the frontend after contract changes (install missing npm dependencies first). Review regeneration and run relevant tests.
4. Run tests frequently during development
5. Commit to feature branch regularly

 **Database Work** :

1. Open SSMS 22
2. Backup database before changes
3. Review and apply version-controlled T-SQL scripts for modifications
4. Test changes in SSMS
5. Update EF persistence entities and mappings
6. Align EF persistence mappings and test; no EF migrations.

 **Debugging Production Issues** :

1. Switch to Visual Studio 2022
2. Enable remote debugging only on an authorized target, preferably staging; disable it afterward
3. Attach debugger to running application
4. Investigate and document findings
5. Fix in staging branch, test, then PR to production branch

---

## Commit messages

When generating a commit message:
- Use simple, non-technical English that non-developers understand.
- Start with a short, descriptive title.
- Add one blank line after the title.
- Then use short "- " bullet points describing what changed.
- Avoid technical jargon, code names, file names, and type prefixes.
- Only describe changes supported by the diff; do not invent benefits.
- Do not use headings, bold formatting, or code fences.

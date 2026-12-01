# Documentation Overview

Start here for the reusable development standards. Logical responsibilities do not prescribe physical project layout.

## Architecture

- [API and Error Handling](Architecture/API-and-Error-Handling.md)
- [Architecture Overview](Architecture/Architecture-Overview.md)
- [Backend Architecture](Architecture/Backend-Architecture.md)
- [Persistence and Transaction Management](Architecture/Persistence-and-Transaction-Management.md)

## Development

- [Angular Architecture and Development](Development/Angular-Architecture-and-Development.md)
- [CSharp Coding Standards](Development/CSharp-Coding-Standards.md)
- [Development Workflow](Development/Development-Workflow.md)

## Database

- [Database Backup and Recovery](Database/Database-Backup-and-Recovery.md)
- [Database Change Management](Database/Database-Change-Management.md)
- [Database Copy Prod to Dev](Database/Database-Copy-Prod-to-Dev.md)
- [SQL Script Organisation and DbUp](Database/SQL-Script-Organisation-and-DbUp.md)
- [SQL and Schema Standards](Database/SQL-and-Schema-Standards.md)

## Testing

- [Integration System and Acceptance Testing](Testing/Integration-System-and-Acceptance-Testing.md)
- [Requirements and Test Analysis](Testing/Requirements-and-Test-Analysis.md)
- [Unit Testing Standards](Testing/Unit-Testing-Standards.md)

## Operations

- [Azure DevOps and CICD](Operations/Azure-DevOps-and-CICD.md)
- [Configuration and Environment Management](Operations/Configuration-and-Environment-Management.md)
- [Logging and Diagnostics](Operations/Logging-and-Diagnostics.md)

## Cursor and maintenance

Place `docs/` and `.cursor/rules/` at the repository root. [Project rules](../.cursor/rules/project.mdc) coordinate responsibility-based rules; consult relevant rules even when they are not automatically attached. Verify discovery and activation in Cursor. Instructions guide Agent behavior, not guarantee compliance. Use project references, namespace boundaries, analyzers, architecture tests and review where appropriate. No custom agents, skills or commands are required. Human documentation explains the rationale and procedures; Cursor rules are actionable standards. Update both consistently. Preserve unrelated decisions; record major decisions and gaps. Keep images with their owning section when needed. Start with [Development Workflow](Development/Development-Workflow.md) and [Requirements and Test Analysis](Testing/Requirements-and-Test-Analysis.md).

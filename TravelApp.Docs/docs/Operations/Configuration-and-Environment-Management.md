# Configuration and Environment Management

Use this guide to find, add, change, or remove application configuration values. Use the actual ASP.NET Core startup project, wherever the Presentation layer is hosted. Use User Secrets for local development values, including local-only development credentials if needed; hosted sensitive values belong in Key Vault. User Secrets are not an encrypted production secret store. Never paste real values into Copilot/chat, commits or logs.

## Quick Overview

Store values in these places:

- Local development: **User Secrets**
- Staging and Production: **Azure Web App App Settings**
- Secrets only in: **Azure Key Vault**

## What Belongs Where

- Non-sensitive app settings for local development belong in User Secrets.
- Non-sensitive app settings for staging and production belong in Azure Web App App Settings.
- Real secrets, if any, belong in Azure Key Vault.

## Local Development

### Where to find values

- CLI: run `dotnet user-secrets list` in the startup project folder.
- Visual Studio: right-click the startup project and select **Manage User Secrets**.

### Add or change a value

1. Open a terminal in the startup project folder.
2. Run `dotnet user-secrets set "Section:Key" "value"`.
3. Repeat for each value you want to add or update.

Example:

```bash
dotnet user-secrets set "AzureAd:ClientId" "00000000-0000-0000-0000-000000000000"
```

### Remove a value

1. Open a terminal in the startup project folder.
2. Run `dotnet user-secrets remove "Section:Key"`.

Example:

```bash
dotnet user-secrets remove "AzureAd:ClientId"
```

### View in Visual Studio

1. Right-click the startup project.
2. Select **Manage User Secrets**.
3. Edit the JSON directly.

## Staging and Production

Staging and Production use the same steps.

### Where to find values

1. Open the Azure Portal.
2. Open the Web App for Staging or Production.
3. Under **Settings** --> select **Environment variables** --> tab **App settings**.

### Add or change a value

1. Select **Add**.
2. Enter the setting name.
3. Enter the value.
4. Select **Apply** or **Save**.

Example:

```text
AzureAd__ClientId = 00000000-0000-0000-0000-000000000000
```

### Remove a value

1. Open the Web App in Azure Portal.
2. Under **Settings** --> select **Environment variables** --> tab **App settings**.
3. 3. CLick Delete the setting on the right.
4. Select **Apply** or **Save**.

## Key Vault

Use Key Vault only when you actually have secrets to store.

### Connect the Web App to Key Vault

1. Enable **System assigned managed identity** on the Web App.
2. Grant that identity **Key Vault Secrets User** access on the vault.
3. Confirm the Web App can read secrets from the vault.

### Create a secret

1. Open the Key Vault in Azure Portal.
2. Select **Secrets**.
3. Select **Generate/Import**.
4. Enter the secret name and value.
5. Select **Create**.

### Use a secret from App Settings

1. Open the Web App.
2. Go to **Environment variables** > **App settings**.
3. Add a setting that points to the secret URI.

Example:

```text
MySecret = @Microsoft.KeyVault(SecretUri=https://<vault-name>.vault.azure.net/secrets/<secret-name>/)
```

### Modify or remove a secret

1. Update or delete the secret in Key Vault.
2. Update or delete the matching App Setting in the Web App.
3. Save the Web App settings.

## Example Placeholder Values

Use placeholder values like these in documentation:

```text
AzureAd__ClientId = 00000000-0000-0000-0000-000000000000
ConnectionStrings__ApplicationDb = Server=tcp:<server>.database.windows.net;Initial Catalog=<database>;Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;
AzureMonitor__WorkspaceId = 00000000-0000-0000-0000-000000000000
APPLICATIONINSIGHTS_CONNECTION_STRING = InstrumentationKey=00000000-0000-0000-0000-000000000000;IngestionEndpoint=https://<region>.in.applicationinsights.azure.com/
```

## Underscore Format

- Single `_` is just part of the name.
- Double `__` means nested config, like `AzureAd__ClientId` mapping to `AzureAd:ClientId`.

## Angular browser configuration

Everything shipped in JavaScript, static JSON, or Angular environment files is public to browser users. Keep database credentials, signing keys, client secrets and privileged API keys in backend configuration/Key Vault only. Use a relative `/api` base URL for same-origin deployments where supported by the generated client configuration. Configure its base URL/auth through supported providers/settings, never by hand-editing generated files. The local OpenAPI generation document URL is separate from the runtime API base URL; use the configured development endpoint, not production or embedded credentials. During development, configure an Angular CLI proxy for the local HTTPS API if needed; use trusted local certificates. For separate origins, use an explicitly allowed API origin and a public API base URL. Angular build-time file replacements are not server-side environment variables; to promote the same artifact, use a documented public runtime configuration file if necessary. Never ship production secrets in frontend build arguments or assets.

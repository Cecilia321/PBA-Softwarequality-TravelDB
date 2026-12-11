# Logging and Diagnostics Guide

This guide explains how this app logs, where to find logs, what to check when something fails, and how to change the logging setup.

## Where Logs Go

### Azure Portal - Azure Application Insights

- This is the main place to search for application exceptions, request failures, and traces in Azure.
- Application Insights is the quickest way to find an exception after deployment.
- It helps you see what happened just before the error.

How to use it:

1. Open the Azure Portal.
2. Search for **Application Insights**.
3. Open the Application Insights resource used by this app (select the resource for the intended environment).
4. Go to **Failures** to see exceptions.
5. Go to **Logs** to search traces and requests.
6. Go to **Live Metrics** if you want near real-time activity.

### Azure Portal - Azure Web App Log Stream

- This is where you watch the live logs from the Web App.
- It shows the running output after App Service logging is enabled in the App Service logs settings page.
- It is the place to check when you want to see what the app is writing right now.

How to use it:

1. Open the Azure Portal.
2. Open the **Web App**.
3. In the left menu and open **Log stream** to watch the live logs.
4. If no logs are appearing, open **App Service logs** first and make sure Application Logging is on and set to the right level. (Information)
5. Save any App Service logs setting changes, then return to **Log stream**.

### Local development

- The app writes logs to the console output of the process that is running it.
- If you run the app from Visual Studio Code or Visual Studio, the main place to look is the terminal or debug output window.

How to use it:

1. Start the app locally.
2. Reproduce the problem.
3. Look at the terminal window where the app is running.
4. Search for `Error`, the class name, or the exception message.

## Example App Service logs settings

Example baseline, not a claim about an existing deployment. Confirm actual provider filters and settings in the intended environment.

| Setting                          | Value           | What this setting does                                                                                                                                                                                                               |
| -------------------------------- | --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Application logging (Filesystem) | On              | This saves App Service logs to the Web App file system, so logs show up in**Log Stream**.                                                                                                                                     |
| Level                            | `Information` | This sets the minimum App Service log level.<br />See section "**Logger Levels And Where They Show Up**" for level explaination.                                                                                               |
| Application logging (Blob)       | Off             | This saves App Service logs to Blob storage instead of the file system.<br />It is better for longer retention and more durable storage, but it needs more Azure setup.<br />Usually used when you want logs kept for a longer time. |
| Web server logging               | Off             | This controls IIS or web server logs.<br />Turning it on can help with server-level troubleshooting, but it adds extra log noise and is not needed for normal app logging.                                                           |
| Detailed error messages          | Off             | This controls whether Azure shows more detailed server error pages.<br />Turning it on can help during debugging, but it may expose more internal error details, than you would normally use.                                       |
| Failed request tracing           | Off             | This turns on request tracing for failed HTTP requests.<br />It is useful when you need to investigate exactly why a request failed, but it can create a lot of extra log data.                                                      |

## Logger Levels And Where They Show Up

`ILogger` levels describe how detailed or serious a message is. Azure App Service log settings are thresholds that decide the lowest level Azure keeps. Application Insights is separate and has its own telemetry pipeline.

| App Service level | Includes from ILogger:                                                      |
| ----------------- | --------------------------------------------------------------------------- |
| `Verbose`       | `Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical` |
| `Information`   | `Information`, `Warning`, `Error`, `Critical`                       |
| `Warning`       | `Warning`, `Error`, `Critical`                                        |
| `Error`         | `Error`, `Critical`                                                     |

### Example logging baseline:

- **App Service logs settings** can be set to App Service level **`Information`**, so **Log stream** keeps `Information`, `Warning`, `Error`, and `Critical`.
- the API startup `Program.cs` can use `ILogger` levels: `application namespace = Information `, `Microsoft = Warning `, and `System = Warning`.

| ILogger level   | Local terminal         | App Service logs / Log Stream           | Application Insights                             |
| --------------- | ---------------------- | --------------------------------------- | ------------------------------------------------ |
| `Trace`       | If enabled by local category/provider filters. | No, not at App Service `Information`. | Only if telemetry provider filters allow it.          |
| `Debug`       | If enabled by local category/provider filters. | No, not at App Service `Information`. | Only if telemetry provider filters allow it.          |
| `Information` | If enabled by local category/provider filters. | Yes.                                    | If enabled by telemetry provider filters and sampling. |
| `Warning`     | If enabled by local category/provider filters. | Yes.                                    | If enabled by telemetry provider filters and sampling. |
| `Error`       | If enabled by local category/provider filters. | Yes.                                    | If enabled by telemetry provider filters and sampling. |
| `Critical`    | If enabled by local category/provider filters. | Yes.                                    | If enabled by telemetry provider filters and sampling. |

**Log Stream** follows the same cutoff as the **App Service logs** setting.

## Where To Check When Something Fails

Rule of thumb:

- If it's Exceptions go to **Application Insights** first.
- If you want to see Live app behavior goes to **Log stream** first.

| Problem type                   | Check here on Application Insights                                                       |
| ------------------------------ | ---------------------------------------------------------------------------------------- |
| App never starts               | Check **Log stream** first . Then Application Insights under **Failures**.             |
| Controller/API exception       | Check Application Insights under **Failures**. Then **Log stream**.                    |
| Angular page or component error | Check browser DevTools Console and Network first; correlate API failures with Application Insights. Client-side errors are not automatically server logs.                  |
| Health check fails             | Check **Log stream** first. Then Application Insights under **Logs** or **Failures**. |

## How To Change The Logging Setup

### Change the app-wide logging rules

- `Program.cs` controls the main logging setup.
- This controls how noisy the app is.
- It keeps framework logs lower and app logs easier to read.
- Application Insights telemetry is enabled only when `APPLICATIONINSIGHTS_CONNECTION_STRING` or `ApplicationInsights:ConnectionString` is present.
- If that setting is missing, the app still starts locally and uses console plus Azure Web App diagnostics.

How to do it:

1. Open the API startup `Program.cs`.
2. Find the `Application Insights and Logging` section.
3. Change the filter level for the namespace you want to tune.
4. Save the file and restart the app.

Example configuration:

```csharp
if (string.IsNullOrWhiteSpace(applicationInsightsConnectionString) is false)
{
	builder.Services.AddApplicationInsightsTelemetry(options =>
	{
		options.ConnectionString = applicationInsightsConnectionString;
	});
}
builder.Logging.AddAzureWebAppDiagnostics();
builder.Logging.AddFilter("YourApplicationNamespace", LogLevel.Information);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
```

### Change how Azure stores logs

- Azure App Service decides whether logs go to **Filesystem** or **Blob**.
- This decides where Azure stores the server-side logs.
- It is the main switch when logs do not appear in Azure.

How to do it:

1. Open the Azure Portal.
2. Open the **Web App**.
3. Go to **Monitoring** > **App Service logs**.
4. Turn on **Application Logging**.
5. Pick the log level you want.
6. Choose **Filesystem** for quick debugging or **Blob** for longer retention.
7. Save the settings.

### Change component or controller logging

- Server-side code uses `ILogger<T>`; Angular browser errors use DevTools or an explicitly configured client telemetry mechanism.
- This keeps the user message simple and the log message useful for debugging.
- It makes it easy to find the error later in Azure.

How to do it:

1. Open the relevant server-side file.
2. Inject `ILogger<T>` if it is not already there.
3. Keep the user-facing toast message short.
4. Log unexpected exceptions once at the handling boundary; expected business errors normally need only a user-facing message.
5. Include the class or method name in the log message.

### Change the log source in Azure

- Some applications define `AzureMonitor:WorkspaceId` for workspace-specific integration. This is an optional application-defined setting, not a universal telemetry configuration.
- Verify the workspace association and Application Insights connection string separately: the workspace ID alone does not configure the telemetry exporter. Inspect the actual app usage of this setting before changing it.
- If the value is wrong, you will not find the logs where you expect them.

How to do it:

1. Open the Azure Portal.
2. Search for **Log Analytics workspaces**.
3. Open the workspace the app should use. (select the workspace associated with the intended telemetry resource)
4. On the workspace page, open **Overview**.
5. Copy the **Workspace ID** value.
6. If it is not visible on Overview, open **Properties** and copy the same **Workspace ID** value there.
7. Open the Web App.
8. Go to **Settings** > **Environment variables** > under the tab **App settings**. (the intended Dev or Production web app)
9. If the application actually consumes it, find `AzureMonitor__WorkspaceId`.
10. Paste in the Workspace ID you copied.
11. Save and restart the app.

## Related Files

- [Configuration Values Guide](Configuration-and-Environment-Management.md)

## Code-level logging standards

- Use `ILogger<T>`; pass the exception object separately and use structured message templates (`"Failed to update record {RecordId}"`, `recordId`), never interpolation or concatenation for log messages.
- Use meaningful stable property names, safe context, and relevant operation identifiers. Do not log secrets, credentials, tokens, personal data or full request bodies.
- Unexpected failures: Error (Critical for severe system failures); actionable recoverable technical issues: Warning; startup/deployment/lifecycle: Information; detailed diagnostics: Debug/Trace selectively. Avoid noisy success logs and duplicated exception logs.
- Expected business validation/not-found/conflict errors normally do not warrant error logs. Angular handles expected HTTP failures in the owning page or feature and shows safe feedback. Log unexpected server failures at the API boundary; browser errors stay in browser diagnostics unless approved client telemetry is configured. Controllers normally allow exceptions to reach `ApplicationExceptionFilter`.
- Preserve logging filters, Application Insights, Azure Web App diagnostics and configured health endpoint behavior in the API host. Verify actual runtime configuration before changing it; do not expose configuration values.
- Update the operational guide when logging changes; verify local and hosted destinations and filters. 

Example:

```csharp
_logger.LogError(exception, "Failed to update record {RecordId}", recordId);
```

In Application Insights > Logs, start with `traces | order by timestamp desc` or `exceptions | order by timestamp desc` when using the application-scoped schema. In workspace-scoped Logs use `AppTraces | order by TimeGenerated desc` or `AppExceptions | order by TimeGenerated desc`. Filter by time and operation ID, inspect custom dimensions/properties for RecordId, and verify the selected resource/environment. Sampling, ingestion delay, and per-provider filters mean not every console log appears in Azure.

## Angular browser diagnostics

1. Start the frontend and API separately or through the configured local host. Open browser DevTools > Console for client errors and Network for HTTP calls. The Angular CLI terminal shows build/compiler messages; the backend terminal shows server `ILogger` output.
2. Inspect failed request status, safe error details and correlation/trace ID. Match timestamp and trace identifier with API Application Insights or server logs. Do not copy tokens, cookies, request bodies or personal information into bug reports.
3. On Azure, App Service Log Stream shows server process logs, not browser JavaScript console output. For browser exceptions in hosted environments, use DevTools or an explicitly configured, privacy-reviewed client telemetry SDK. Enable client telemetry only when required; do not assume server instrumentation automatically captures it.
4. Unexpected client errors should be recorded at one owning boundary with safe structured context. Expected HTTP business errors are UI states, not error-level telemetry. Avoid duplicating a server exception log as a client exception event.

using System.Diagnostics;

namespace TravelApp.API.Development
{
    public static class PostmanStartupExtensions
    {
        public static void UsePostmanSynchronization(this WebApplication app)
        {
            if (app.Environment.IsDevelopment() is false)
            {
                return;
            }

            bool isEnabled = app.Configuration
                .GetValue<bool>("Postman:Enabled");

            if (isEnabled is false)
            {
                return;
            }

            app.Lifetime.ApplicationStarted.Register(() =>
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string? baseUrl = app.Urls.FirstOrDefault(url =>
                            url.StartsWith("https://",
                                StringComparison.OrdinalIgnoreCase));

                        baseUrl ??= app.Urls.FirstOrDefault(url =>
                            url.StartsWith("http://",
                                StringComparison.OrdinalIgnoreCase));

                        if (string.IsNullOrWhiteSpace(baseUrl))
                        {
                            app.Logger.LogWarning(
                                "Postman synchronization skipped. " +
                                "No application URL was found.");

                            return;
                        }

                        string scriptPath = Path.Combine(
                            app.Environment.ContentRootPath,
                            "Development",
                            "Sync-PostmanCollection.ps1");

                        string openApiPath =
                            app.Configuration["Postman:OpenApiPath"]
                            ?? "/swagger/v1/swagger.json";

                        string collectionName =
                            app.Configuration["Postman:CollectionName"]
                            ?? "Local API";

                        var processStartInfo = new ProcessStartInfo
                        {
                            FileName = "pwsh",
                            WorkingDirectory =
                                app.Environment.ContentRootPath,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };

                        processStartInfo.ArgumentList.Add("-NoProfile");
                        processStartInfo.ArgumentList.Add("-NonInteractive");
                        processStartInfo.ArgumentList.Add("-File");
                        processStartInfo.ArgumentList.Add(scriptPath);

                        processStartInfo.ArgumentList.Add("-BaseUrl");
                        processStartInfo.ArgumentList.Add(baseUrl);

                        processStartInfo.ArgumentList.Add("-OpenApiPath");
                        processStartInfo.ArgumentList.Add(openApiPath);

                        processStartInfo.ArgumentList.Add("-CollectionName");
                        processStartInfo.ArgumentList.Add(collectionName);

                        using var process = Process.Start(processStartInfo);

                        if (process is null)
                        {
                            throw new InvalidOperationException(
                                "Could not start Postman synchronization.");
                        }

                        try
                        {
                            await process.WaitForExitAsync(
                                app.Lifetime.ApplicationStopping);
                        }
                        catch (OperationCanceledException)
                        {
                            if (process.HasExited is false)
                            {
                                process.Kill(entireProcessTree: true);
                            }

                            return;
                        }

                        if (process.ExitCode != 0)
                        {
                            app.Logger.LogWarning(
                                "Postman synchronization failed. Exit code: {ExitCode}",
                                process.ExitCode);

                            return;
                        }

                        app.Logger.LogInformation(
                            "Postman synchronization completed for {BaseUrl}",
                            baseUrl);
                    }
                    catch (Exception exception)
                    {
                        app.Logger.LogWarning(
                            exception,
                            "Postman synchronization failed.");
                    }
                });
            });
        }
    }
}
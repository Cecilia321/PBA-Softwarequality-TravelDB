using System.Diagnostics;
using System.Text;

namespace TravelApp.API.Development
{
    public static class PostmanStartupExtensions
    {
        public static void UsePostmanSynchronization(this WebApplication app)
        {
            // If the environment is not development, return
            if (app.Environment.IsDevelopment() is false)
            {
                return;
            }

            // Get the value of the Postman:Enabled configuration key
            bool isEnabled = app.Configuration.GetValue<bool>("Postman:Enabled");
            if (isEnabled is false)
            {
                return;
            }

            // Register startup event to synchronize Postman collection
            app.Lifetime.ApplicationStarted.Register(() =>
            {
                // _ is a discard operator, which is used to ignore the result of the Task.Run method
                _ = Task.Run(async () =>
                {
                    try
                    {
                        // Get the base URL of the application
                        string? baseUrl = app.Urls.FirstOrDefault(url => url.StartsWith("https://", StringComparison.OrdinalIgnoreCase));
                        baseUrl ??= app.Urls.FirstOrDefault(url =>url.StartsWith("http://",StringComparison.OrdinalIgnoreCase));

                        if (string.IsNullOrWhiteSpace(baseUrl))
                        {
                            Console.WriteLine("[PostmanSync] Synchronization skipped. No application URL was found.");
                            return;
                        }

                        // Get the path to the PowerShell script
                        string scriptPath = Path.Combine(app.Environment.ContentRootPath, "Development", "Sync-PostmanCollection.ps1");

                        // Get the path to the OpenAPI specification
                        string openApiPath =app.Configuration["Postman:OpenApiPath"] ?? throw new InvalidOperationException("Postman open API path is not configured.");

                        // Get the name of the collection
                        string collectionName = app.Configuration["Postman:CollectionName"] ?? throw new InvalidOperationException("Postman collection name is not configured.");

                        // ProcessStartInfo is for starting the PowerShell script.
                        // Stien er absolut, så pwsh ikke findes via PATH. (Tilføjet efter SonarCloud analysen)
                        ProcessStartInfo processStartInfo = new ProcessStartInfo
                        {
                            WorkingDirectory = app.Environment.ContentRootPath,
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            StandardOutputEncoding = Encoding.UTF8,
                            StandardErrorEncoding = Encoding.UTF8
                        };

                        if (OperatingSystem.IsWindows())
                        {
                            processStartInfo.FileName = @"C:\Program Files\PowerShell\7\pwsh.exe";
                        }
                        else
                        {
                            processStartInfo.FileName = "/usr/bin/pwsh";
                        }

                        if (File.Exists(processStartInfo.FileName) is false)
                        {
                            throw new InvalidOperationException($"Could not start Postman synchronization. PowerShell was not found at {processStartInfo.FileName}.");
                        }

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
                            throw new InvalidOperationException("Could not start Postman synchronization.");
                        }
                        
                        // Log the output from the process
                        process.OutputDataReceived += (sender, eventArgs) =>
                        {
                            string? lineThatWillBeLogged = eventArgs.Data;

                            if (string.IsNullOrWhiteSpace(lineThatWillBeLogged) is false)
                            {
                                Console.WriteLine(lineThatWillBeLogged.StartsWith("[PostmanSync]") ? lineThatWillBeLogged : $"[PostmanSync] {lineThatWillBeLogged}");
                            }
                        };

                        // Log the error output from the process
                        process.ErrorDataReceived += (sender, eventArgs) =>
                        {
                            string? lineThatWillBeLogged = eventArgs.Data;

                            if (string.IsNullOrWhiteSpace(lineThatWillBeLogged) is false)
                            {
                                Console.WriteLine(lineThatWillBeLogged.StartsWith("[PostmanSync]") ? lineThatWillBeLogged : $"[PostmanSync] {lineThatWillBeLogged}");
                            }
                        };
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();

                        try
                        {
                            await process.WaitForExitAsync(app.Lifetime.ApplicationStopping);
                            process.WaitForExit();
                        }
                        catch (OperationCanceledException)
                        {
                            if (process.HasExited is false)
                            {
                                process.Kill(entireProcessTree: true);
                            }

                            return;
                        }

                        // If the process failed, log a warning
                        if (process.ExitCode != 0)
                        {
                            Console.WriteLine($"[PostmanSync] Synchronization failed. Exit code: {process.ExitCode}");
                            return;
                        }

                        // If the process completed successfully, log a message
                        Console.WriteLine($"[PostmanSync] Synchronization completed for {baseUrl}");
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine($"[PostmanSync] Synchronization failed. {exception.Message}");
                    }
                });
            });
        }
    }
}
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Net.NetworkInformation;
using TravelDb.Setup.Services;

namespace TravelApp.EndToEndTests.Setup;

/// <summary>Provides the shared environment for end-to-end tests.</summary>
public class EndToEndFixture : IAsyncLifetime
{
    //En Process repræsenterer et program, som kører på computeren.
    private Process? backendProcess;
    private Process? frontendProcess;

    /// <summary>Installs Chromium for Playwright and starts the backend and frontend.</summary>
    private static readonly string[] ChromiumInstallArguments = ["install", "chromium"];

    /// <summary>Connection string for the E2E test database.</summary>
    public static string ConnectionString
    {
        get
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(TestDatabaseService.ConnectionString);
            builder.InitialCatalog = "TravelAppDB_E2E";
            return builder.ConnectionString;
        }
    }

    /// <summary>Initializes the E2E test environment.</summary>
    public async ValueTask InitializeAsync()
    {
        EnsureBackendPortsAreAvailable();
        EnsureFrontendPortIsAvailable();

        // Install Chromium for Playwright. This is necessary for running browser tests.
        int installExitCode = Microsoft.Playwright.Program.Main(ChromiumInstallArguments);

        if (installExitCode != 0)
        {
            throw new InvalidOperationException($"Playwright kunne ikke installere Chromium (exitkode {installExitCode}).");
        }

        string connectionString = ConnectionString;

        await TestDatabaseService.RecreateAsync(
            connectionString, startDocker: true);

        try
        {
            backendProcess = StartBackend(connectionString);
            await WaitForBackendAsync(backendProcess);

            frontendProcess = StartFrontend();
            await WaitForFrontendAsync(frontendProcess);
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    /// <summary>Cleans up the E2E test environment.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            await StopFrontendAsync();
        }
        finally
        {
            await StopBackendAsync();
        }
    }

    private static Process StartBackend(string connectionString)
    {
        string apiProjectPath = FindApiProjectPath();

        //ProcessStartInfo anvendes til at konfigurere, hvordan processen skal startes.
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = Path.GetDirectoryName(apiProjectPath)!,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add("run");
        startInfo.ArgumentList.Add("--project");
        startInfo.ArgumentList.Add(apiProjectPath);
        startInfo.ArgumentList.Add("--launch-profile");
        startInfo.ArgumentList.Add("https");

        startInfo.Environment["ConnectionStrings__TravelDb"] = connectionString;

        return Process.Start(startInfo) ?? throw new InvalidOperationException("The backend could not be started.");
    }

    private static string FindApiProjectPath()
    {
        //FindApiProjectPath()
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            string path = Path.Combine(
                directory.FullName,
                "TravelApp.API",
                "TravelApp.API.csproj");

            if (File.Exists(path))
            {
                return path;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not find TravelApp.API.csproj.");
    }

    //Denne metode er en sikkerhedsforanstaltning. Hvis den almindelige backend allerede kører, vil vores fixture afbryde opsætningen med en fejlbesked.
    //Kontrollen reducerer også risikoen for, at vores readiness-check ved en fejl får svar fra den almindelige backend.
    private static void EnsureBackendPortsAreAvailable()
    {
        bool portInUse = IPGlobalProperties
            .GetIPGlobalProperties()
            .GetActiveTcpListeners()
            .Any(endpoint => endpoint.Port is 7189 or 5189);

        if (portInUse)
        {
            throw new InvalidOperationException("A backend port is already in use. Stop the running backend before starting E2E tests.");
        }
    }

    //Når vi kalder Process.Start(), betyder det ikke, at backenden allerede er klar til at modtage requests.
    private static async Task WaitForBackendAsync(Process process)
    {
        HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
            AllowAutoRedirect = false,
            UseProxy = false
        };

        using HttpClient client = new HttpClient(handler);

        client.Timeout = TimeSpan.FromSeconds(2);

        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed < TimeSpan.FromMinutes(2))
        {
            if (process.HasExited)
            {
                throw new InvalidOperationException( $"The backend exited with code {process.ExitCode}.");
            }

            try
            {
                using HttpResponseMessage response = await client.GetAsync("https://localhost:7189/api/ready");

                if (response.IsSuccessStatusCode)
                {
                    string body = await response.Content.ReadAsStringAsync();

                    if (bool.TryParse(body, out bool isReady) && isReady)
                    {
                        return;
                    }
                }
            }
            catch (HttpRequestException)
            {
                // The backend is not ready yet.
            }
            catch (TaskCanceledException)
            {
                // The readiness request timed out.
            }

            await Task.Delay(500);
        }

        throw new TimeoutException("The backend did not become ready within two minutes.");
    }

    //Når alle testene er færdige, skal vores fixture stoppe backenden igen.
    private async Task StopBackendAsync()
    {
        if (backendProcess is null)
        {
            return;
        }

        try
        {
            if (backendProcess.HasExited is false)
            {
                backendProcess.Kill(entireProcessTree: true);

                await backendProcess.WaitForExitAsync();
            }
        }
        finally
        {
            backendProcess.Dispose();
            backendProcess = null;
        }
    }

    #region Frontend
    // Starter Angular-frontenden med HTTPS og den eksisterende proxy.
    private static Process StartFrontend()
    {
        string frontendDirectory = FindFrontendDirectory();

        string angularCliPath = Path.Combine(
            frontendDirectory,
            "node_modules",
            "@angular",
            "cli",
            "bin",
            "ng.js");

        if (File.Exists(angularCliPath) is false)
        {
            throw new FileNotFoundException("Angular CLI was not found. Run npm ci in the frontend directory.");
        }

        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "node",
            WorkingDirectory = frontendDirectory,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add(angularCliPath);
        startInfo.ArgumentList.Add("serve");
        startInfo.ArgumentList.Add("--ssl");
        startInfo.ArgumentList.Add("--proxy-config");
        startInfo.ArgumentList.Add("proxy.conf.json");
        startInfo.ArgumentList.Add("--port");
        startInfo.ArgumentList.Add("4200");

        return Process.Start(startInfo) ?? throw new InvalidOperationException("The frontend could not be started.");
    }

    // Finder Angular-projektets placering i repository.
    private static string FindFrontendDirectory()
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            string path = Path.Combine(
                directory.FullName,
                "TravelApp.Frontend",
                "travel-app-frontend");

            if (File.Exists(Path.Combine(path, "package.json")))
            {
                return path;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not find the frontend directory.");
    }

    // Sikrer, at der ikke allerede kører en frontend på port 4200.
    private static void EnsureFrontendPortIsAvailable()
    {
        bool portInUse = IPGlobalProperties
            .GetIPGlobalProperties()
            .GetActiveTcpListeners()
            .Any(endpoint => endpoint.Port == 4200);

        if (portInUse)
        {
            throw new InvalidOperationException("The frontend port is already in use. Stop the running frontend before starting E2E tests.");
        }
    }

    // Venter på, at Angular-frontenden er klar til at modtage requests.
    private static async Task WaitForFrontendAsync(Process process)
    {
        HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
            AllowAutoRedirect = false,
            UseProxy = false
        };

        using HttpClient client = new HttpClient(handler);

        client.Timeout = TimeSpan.FromSeconds(2);

        Stopwatch stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed < TimeSpan.FromMinutes(2))
        {
            if (process.HasExited)
            {
                throw new InvalidOperationException($"The frontend exited with code {process.ExitCode}.");
            }

            try
            {
                using HttpResponseMessage response = await client.GetAsync("https://localhost:4200");

                if (response.IsSuccessStatusCode)
                {
                    string body = await response.Content.ReadAsStringAsync();

                    if (body.Contains("<app-root>"))
                    {
                        return;
                    }
                }
            }
            catch (HttpRequestException)
            {
                // The frontend is not ready yet.
            }
            catch (TaskCanceledException)
            {
                // The readiness request timed out.
            }

            await Task.Delay(500);
        }

        throw new TimeoutException("The frontend did not become ready within two minutes.");
    }

    // Stopper den frontendproces, som fixturen har startet.
    private async Task StopFrontendAsync()
    {
        if (frontendProcess is null)
        {
            return;
        }

        try
        {
            if (frontendProcess.HasExited is false)
            {
                frontendProcess.Kill(entireProcessTree: true);

                await frontendProcess.WaitForExitAsync();
            }
        }
        finally
        {
            frontendProcess.Dispose();
            frontendProcess = null;
        }
    }
    #endregion
}
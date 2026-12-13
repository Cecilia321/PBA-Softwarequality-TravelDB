using System.Diagnostics;

namespace TravelDb.Setup.Services;

//Denne klasse har ansvaret for at starte en SQL Server Docker-container ved hjælp af Docker Compose.
/// <summary>Starts the SQL Server container with Docker Compose.</summary>
public class DockerService
{
    /// <summary>Finds compose.yaml and starts the SQL Server container.</summary>
    /// <exception cref="Exception">Thrown when Docker cannot start or the container fails to start.</exception>
    //Finder compose.yaml og starter Docker-containeren.
    // Metoden bruger ingen felter på objektet. (Tilføjet efter SonarCloud analysen)
    public static async Task StartAsync()
    {
        string composeFile = FindComposeFile();
        string dockerPath;

        if (OperatingSystem.IsWindows())
        {
            dockerPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                "Docker", "Docker", "resources", "bin", "docker.exe");

            if (!File.Exists(dockerPath))
            {
                dockerPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "DockerDesktop", "resources", "bin", "docker.exe");
            }
        }
        else
        {
            dockerPath = "/usr/bin/docker";
        }

        if (!File.Exists(dockerPath))
        {
            throw new FileNotFoundException("Docker CLI blev ikke fundet.", dockerPath);
        }

        // Process.Start bruges til at starte en ny proces, i dette tilfælde Docker Compose, med de angivne argumenter.
        // Docker startes via den absolutte sti til installationen.
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = dockerPath,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add("compose");
        startInfo.ArgumentList.Add("-f");
        startInfo.ArgumentList.Add(composeFile);
        startInfo.ArgumentList.Add("up");
        startInfo.ArgumentList.Add("-d");

        using Process? proces = Process.Start(startInfo);

        if (proces is null)
        {
            throw new Exception("Docker kunne ikke startes");
        }

        // WaitForExitAsync venter på, at processen afsluttes, før den fortsætter. Dette sikrer, at Docker-containeren er startet, før vi går videre.
        await proces.WaitForExitAsync();

        if (proces.ExitCode != 0)
        {
            throw new Exception("Docker-containeren kunne ikke startes. " + "Kontroller at Docker Desktop kører.");
        }
    }


    /// <summary>Finds compose.yaml by walking up from the program folder.</summary>
    /// <returns>The full path to compose.yaml.</returns>
    /// <exception cref="FileNotFoundException">Thrown when compose.yaml cannot be found.</exception>
    //Finder compose.yaml ved at gå op gennem mappestrukturen.
    private static string FindComposeFile()
    {
        //DirectoryInfo er en klasse der repræsenterer en mappe på filsystemet, her finder den den mappe hvor programmet kører fra
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, "compose.yaml");

            if (File.Exists(path))
            {
                return path;
            }

            //går "op" i mappestrukturen indtil den finder compose.yaml
            directory = directory.Parent;
        }

        throw new FileNotFoundException("Kunne ikke finde compose.yaml.");
    }
}
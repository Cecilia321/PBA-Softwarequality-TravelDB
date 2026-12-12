//bruges til at finde SQL-scripts, der er injiceret i programmet
using TravelDb.Setup.Services;

const string databaseName = "TravelAppDB";
const string password = "TravelDB!2026Local";

//sqlServer
var masterConnectionString =
    $"Server=localhost,14330;" +
    $"Database=master;" +
    $"User Id=sa;" +
    $"Password={password};" +
    $"TrustServerCertificate=True;" +
    $"Encrypt=False;";

var travelDbConnectionString =
    $"Server=localhost,14330;" +
    $"Database={databaseName};" +
    $"User Id=sa;" +
    $"Password={password};" +
    $"TrustServerCertificate=True;" +
    $"Encrypt=False;";

DockerService dockerService = new DockerService();
DatabaseService databaseService = new DatabaseService();
MigrationService migrationService = new MigrationService();

try
{
    // CI kalder dette, når Postman eller end-to-end skal have en ny database.
    // RecreateAsync bruger TRAVELAPP_TEST_CONNECTION_STRING, når den er sat.
    if (args.Contains("--test-database"))
    {
        Console.WriteLine("Kører test-databaseopsætning...");
        await new TestDatabaseService().RecreateAsync();
        Console.WriteLine("Testdatabasen er klar.");
        return 0;
    }

    Console.WriteLine("TravelDb setup" + "\n");

    // 1. Start Dcker - container
    Console.WriteLine("Starter SQL Server Docker-container...");
    await dockerService.StartAsync();
    Console.WriteLine("SQL Server Docker-container startet");

    // 2. Vent på SQL Server
    Console.WriteLine("Venter på SQL Server...");
    await databaseService.WaitUntilReadyAsync(masterConnectionString);
    Console.WriteLine("SQL Server er klar.");

    // 3. Opret databasen hvis den ikke findes 
    Console.WriteLine($"Kontrollerer database '{databaseName}'");
    await databaseService.CreateDatabaseIfMissingAsync(masterConnectionString, databaseName);
    Console.WriteLine($"Database '{databaseName}' er klar.");

    // 4. Kør DbUp migrations
    Console.WriteLine("Kører database-scripts...");
    migrationService.Run(travelDbConnectionString); //med docker : travelDbConnectionString
    Console.WriteLine("Databaseopdateringen blev gennemført!");

    // 6. Opsætning færdig
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Database setup gennemført." + "\n" + "Server: localhost,1433" + "\n" + $"Database: {databaseName}" + "\n" + "User: sa");
    Console.ResetColor();

    // Databasen er klar
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Databasen er klar!");
    Console.ResetColor();

    return 0;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Der opstod en fejl:" + "\n" + ex.Message);
    Console.ResetColor();

    return -1;
}
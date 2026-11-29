using Microsoft.Data.SqlClient;

namespace TravelDb.Setup.Services;

/// <summary>Creates a fresh, migrated database for integration tests.</summary>
public class TestDatabaseService
{
    public const string DatabaseName = "TravelAppDB_Test";
    private const string Password = "TravelDB!2026Local";   // same as Program.cs

    private static readonly string MasterConnectionString =
        $"Server=localhost,14330;Database=master;User Id=sa;Password={Password};TrustServerCertificate=True;Encrypt=False;";

    /// <summary>Connection string for the test database.</summary>
    public static string ConnectionString { get; } =
        $"Server=localhost,14330;Database={DatabaseName};User Id=sa;Password={Password};TrustServerCertificate=True;Encrypt=False;";

    /// <summary>Starts SQL Server, then drops and recreates the test database and runs all scripts.</summary>
    public async Task RecreateAsync()
    {
        await new DockerService().StartAsync();

        var databaseService = new DatabaseService();
        await databaseService.WaitUntilReadyAsync(MasterConnectionString);

        await DropIfExistsAsync();
        await databaseService.CreateDatabaseIfMissingAsync(MasterConnectionString, DatabaseName);

        new MigrationService().Run(ConnectionString);
    }

    private static async Task DropIfExistsAsync()
    {
        await using var connection = new SqlConnection(MasterConnectionString);
        await connection.OpenAsync();

        string sql = $"""
            IF DB_ID('{DatabaseName}') IS NOT NULL
            BEGIN
                ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{DatabaseName}];
            END
            """;

        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
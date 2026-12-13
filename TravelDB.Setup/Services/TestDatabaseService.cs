using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace TravelDb.Setup.Services;

/// <summary>Creates a fresh, migrated database for automated tests.</summary>
public class TestDatabaseService
{
    /// <summary>Connection string for the test database.</summary>
    public static string ConnectionString
    {
        get
        {
            // Pipelinen sætter denne variabel. Lokalt er den tom, og så bruges appsettings.json.
            string? pipelineConnectionString = Environment.GetEnvironmentVariable("TRAVELAPP_TEST_CONNECTION_STRING");

            if (string.IsNullOrWhiteSpace(pipelineConnectionString) is false)
            {
                return pipelineConnectionString;
            }

            return GetAppSettingsConnectionString();
        }
    }
    /// <summary>
    /// Drops and recreates the specified test database and runs all scripts.
    /// </summary>
    public static async Task RecreateAsync(string connectionStringForTests, bool startDocker)
    {
        string masterConnectionString = GetMasterConnectionString(connectionStringForTests);
        string databaseName = GetDatabaseName(connectionStringForTests);

        if (databaseName is not ("TravelAppDB_Test" or "TravelAppDB_E2E" or "TravelDB_Integration" or "TravelDB_Postman"))
        {
            throw new InvalidOperationException("Only dedicated test databases may be recreated.");
        }

        if (startDocker)
        {
            await DockerService.StartAsync();
        }

        await DatabaseService.WaitUntilReadyAsync(masterConnectionString);
        await DropIfExistsAsync(masterConnectionString, databaseName);
        await DatabaseService.CreateDatabaseIfMissingAsync(masterConnectionString, databaseName);
        MigrationService.Run(connectionStringForTests);
    }


    /// <summary>
    /// Drops and recreates the test database and runs all scripts.
    /// Starts the local SQL Server container only when no CI connection string is set.
    /// </summary>
    public static async Task RecreateAsync()
    {
        string? githubPipelineConnectionString = Environment.GetEnvironmentVariable("TRAVELAPP_TEST_CONNECTION_STRING");

        bool startDocker = string.IsNullOrWhiteSpace(githubPipelineConnectionString);

        await RecreateAsync(ConnectionString, startDocker);
    }

    private static string GetMasterConnectionString(string testConnectionString)
    {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(testConnectionString);
        builder.InitialCatalog = "master"; // InitialCatalog is SqlConnectionStringBuilder property for the database name.
        return builder.ConnectionString;
    }

    private static string GetDatabaseName(string testConnectionString)
    {
        string databaseName = new SqlConnectionStringBuilder(testConnectionString).InitialCatalog; // InitialCatalog is SqlConnectionStringBuilder property for the database name.

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("The test connection string has no database name.");
        }

        return databaseName;
    }
    private static string GetAppSettingsConnectionString()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using FileStream stream = File.OpenRead(path);
        using JsonDocument document = JsonDocument.Parse(stream);
        JsonElement connectionStrings = document.RootElement.GetProperty("ConnectionStrings");
        string? localConnectionString = connectionStrings.GetProperty("TravelDbTest").GetString();

        if (string.IsNullOrWhiteSpace(localConnectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:TravelDbTest is empty in appsettings.json.");
        }

        return localConnectionString;
    }

    private static async Task DropIfExistsAsync(string masterConnectionString, string databaseName)
    {
        // Navnet må ikke skrives direkte ind i SQL-teksten. (Tilføjet efter SonarCloud analysen)
        if (IsSafeDatabaseName(databaseName) is false)
        {
            throw new InvalidOperationException("The test database name contains characters that are not allowed.");
        }

        await using SqlConnection connection = new SqlConnection(masterConnectionString);
        await connection.OpenAsync();

        const string sql = """
            IF DB_ID(@databaseName) IS NOT NULL
            BEGIN
                DECLARE @dropDatabase nvarchar(max) =
                    N'ALTER DATABASE ' + QUOTENAME(@databaseName) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; ' +
                    N'DROP DATABASE ' + QUOTENAME(@databaseName) + N';';
                EXEC sp_executesql @dropDatabase;
            END
            """;

        await using SqlCommand command = new SqlCommand(sql, connection);
        SqlParameter databaseNameParameter = new SqlParameter("@databaseName", databaseName);
        command.Parameters.Add(databaseNameParameter);
        await command.ExecuteNonQueryAsync();
    }

    private static bool IsSafeDatabaseName(string databaseName)
    {
        if (string.IsNullOrEmpty(databaseName))
        {
            return false;
        }

        char firstCharacter = databaseName[0];
        bool startsWithLetterOrUnderscore = char.IsAsciiLetter(firstCharacter) || firstCharacter == '_';

        if (startsWithLetterOrUnderscore is false)
        {
            return false;
        }

        foreach (char character in databaseName)
        {
            bool isAllowedCharacter = char.IsAsciiLetterOrDigit(character) || character == '_';

            if (isAllowedCharacter is false)
            {
                return false;
            }
        }

        return true;
    }
}
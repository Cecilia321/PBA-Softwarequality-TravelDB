using Microsoft.Data.SqlClient;

namespace TravelDb.Setup.Services;

//DatabaseService er ansvarlig for at håndtere database-relaterede operationer, såsom at vente på, at SQL Server er klar, og oprette databasen, hvis den mangler.
/// <summary>Waits for SQL Server, creates the database, and backs it up.</summary>
public class DatabaseService
{
    /// <summary>Tries to connect to SQL Server until it answers, or 60 seconds have passed.</summary>
    /// <param name="connectionString">The SQL Server connection string.</param>
    /// <exception cref="TimeoutException">Thrown when SQL Server is not ready within 60 seconds.</exception>
    //WaitUntilReady tester forbindelsen til SQL Server ved at forsøge at åbne en forbindelse. 
    //Hvis forbindelsen ikke can åbnes, venter den i 2 sekunder og prøver igen, indtil timeout-perioden på 60 sekunder er nået.
    // Metoden bruger ingen felter på objektet. (Tilføjet efter SonarCloud analysen)
    public static async Task WaitUntilReadyAsync(string connectionString)
    {
        TimeSpan timeout = TimeSpan.FromSeconds(60);
        DateTime startTime = DateTime.UtcNow;

        while (DateTime.UtcNow - startTime < timeout)
        {
            try
            {
                // Prøver at åbne en forbindelse til SQL Server
                await using SqlConnection connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                return; // Hvis forbindelsen åbnes, returnerer vi og afslutter metoden
            }
            catch (SqlException)
            {
                // Hvis forbindelsen mislykkes, venter vi i 2 sekunder, før vi prøver igen
                await Task.Delay(2000);
            }
        }
        throw new TimeoutException("SQL Server blev ikke klar inden for 60 sekunder.");
    }

    /// <summary>Creates the database when it does not already exist.</summary>
    /// <param name="masterConnectionString">A connection string for the master database.</param>
    /// <param name="databaseName">The database to create.</param>
    //CreateDatabaseIfMissingAsync laver en ny database, hvis den ikke allerede findes. 
    //Den bruger master-databasen til at kontrollere, om databasen eksisterer, og opretter den, hvis den ikke gør.
    // Metoden bruger ingen felter på objektet. (Tilføjet efter SonarCloud analysen)
    public static async Task CreateDatabaseIfMissingAsync(string masterConnectionString, string databaseName)
    {
        // Opretter en forbindelse til master-databasen
        await using SqlConnection connection = new SqlConnection(masterConnectionString);
        await connection.OpenAsync();

        var sql = """
            IF DB_ID(@DatabaseName) IS NULL
            BEGIN
                DECLARE @Sql NVARCHAR(MAX);

                SET @Sql =
                    'CREATE DATABASE [' +
                    REPLACE(@DatabaseName, ']', ']]') +
                    ']';

                EXEC(@Sql);
            END
            """;

        await using SqlCommand command = new SqlCommand(sql, connection);

        //@DatabaseName parameteren bruges til at undgå SQL-injektion og sikre, at databasenavnet håndteres korrekt.
        // AddWithValue tilføjer parameteren til SQL-kommandoen med det angivne databasenavn.
        command.Parameters.AddWithValue("@DatabaseName", databaseName);
        await command.ExecuteNonQueryAsync();
    }

}
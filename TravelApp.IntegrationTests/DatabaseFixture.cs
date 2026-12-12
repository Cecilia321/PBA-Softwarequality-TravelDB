using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Respawn;
using Respawn.Graph;
using TravelApp.DataAccess.Data;
using TravelDb.Setup.Services;

namespace TravelApp.IntegrationTests;

/// <summary>Provides a SQL Server test database fixture for integration tests.</summary>
/// <remarks>Initializes the test database and supports resetting it between tests. The DbUp SchemaVersions table
/// is preserved during resets.
/// </br>
/// DatabaseFixture runs once when dotnet test starts the Database collection, not after each test.
/// InitializeAsync drops TravelAppDB_Test, creates it again, and runs the SQL scripts.
/// CreateTripRepositoryTests, CreateTripOwnerRepositoryTests, and GetTravelHistoryRepositoryTests share that one database.
/// </br>
/// Each test method then calls ResetAsync before it runs.
/// That deletes the rows left by the previous test.
/// The tables and the identity counters stay, so the next inserted city continues from the last number instead of starting at 1 again.
/// </remarks>
public class DatabaseFixture : IAsyncLifetime
{
    private Respawner _respawner;

    /// <summary>Connection string for "TravelAppDB_Test".</summary>
    // Den læser kun en statisk værdi, så den behøver ikke et objekt. (Tilføjet efter SonarCloud analysen)
    public static string ConnectionString
    { 
        get { return TestDatabaseService.ConnectionString; } 
    }

    /// <inheritdoc/>
    public async ValueTask InitializeAsync()
    {
        // Drops TravelAppDB_Test, creates it again, and runs the SQL scripts once for this test run.
        await new TestDatabaseService().RecreateAsync();

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();

        // DbUp records applied scripts here. Deleting the table would make the next run apply them again.
        Table dbUpSchemaVersionsTable = new Table("SchemaVersions");
        Table[] tablesToIgnore = [dbUpSchemaVersionsTable];
        RespawnerOptions respawnerOptions = new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = tablesToIgnore
        };

        _respawner = await Respawner.CreateAsync(connection, respawnerOptions);
    }

    /// <inheritdoc/>
    public ValueTask DisposeAsync()
    {
        // The SQL Server container and TravelAppDB_Test database stay up for the whole test run.
        // So we don't need to do anything here.
        return ValueTask.CompletedTask;
    }

    /// <summary>Deletes the rows in TravelAppDB_Test. Identity counters are left unchanged.</summary>
    public async Task ResetAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
    }

    /// <summary>Creates a context for TravelAppDB_Test.</summary>
    /// <returns>A <see cref="TravelDbContext"/> connected to the test database.</returns>
    public TravelDbContext CreateContext()  
    {
        var options = new DbContextOptionsBuilder<TravelDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new TravelDbContext(options);
    }
}
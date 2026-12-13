using Microsoft.Data.SqlClient;
using Respawn;
using Respawn.Graph;
using System.Reflection;
using TravelDb.Setup.Services;

namespace TravelApp.EndToEndTests.Setup;

/// <summary>Resets the E2E database and restores its seed data.</summary>
public static class EndToEndDatabaseReset
{
    public static async Task ResetAsync()
    {
        string seedData = await ReadSeedDataAsync();

        await using SqlConnection connection = new SqlConnection(EndToEndFixture.ConnectionString);

        await connection.OpenAsync();

        if (connection.Database != "TravelAppDB_E2E")
        {
            throw new InvalidOperationException("Only the E2E database may be reset.");
        }

        Table dbUpSchemaVersionsTable = new Table("SchemaVersions");
        Table[] tablesToIgnore = [dbUpSchemaVersionsTable];

        RespawnerOptions respawnerOptions = new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = tablesToIgnore
        };

        Respawner respawner = await Respawner.CreateAsync(connection, respawnerOptions);

        await respawner.ResetAsync(connection);

        await using SqlCommand command = new SqlCommand(seedData, connection);

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<string> ReadSeedDataAsync()
    {
        Assembly assembly = typeof(TestDatabaseService).Assembly;

        string resourceName = assembly
            .GetManifestResourceNames()
            .Single(name => name.EndsWith("001_TestData.sql"));

        using Stream stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("The seed data resource could not be found.");

        using StreamReader reader = new StreamReader(stream);

        return await reader.ReadToEndAsync();
    }
}
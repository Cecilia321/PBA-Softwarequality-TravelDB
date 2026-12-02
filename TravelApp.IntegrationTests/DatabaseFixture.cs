using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Respawn;
using TravelApp.DataAccess.Data;
using TravelDb.Setup.Services;

public class DatabaseFixture : IAsyncLifetime
{
    private Respawner _respawner = null!;

    public string ConnectionString => TestDatabaseService.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await new TestDatabaseService().RecreateAsync();

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            TablesToIgnore = new[] { new Respawn.Graph.Table("SchemaVersions") }
        });
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public async Task ResetAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
    }

    public TravelDbContext CreateContext()  
    {
        var options = new DbContextOptionsBuilder<TravelDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new TravelDbContext(options);
    }
}
using System.Data;
using BuildingBlocks.Data;
using Microsoft.Data.SqlClient;

namespace MasterData.API.Data;

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Server=localhost;Database=MasterData;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public IDbConnection CreateConnection()
    {
        // Note: You would typically use the appropriate provider here (e.g., DB2 or SQL Server)
        // For now, we'll use a placeholder or dummy to allow compilation.
        // If Microsoft.Data.SqlClient is not available, this will fail at runtime but satisfy the interface.
        return new SqlConnection(_connectionString);
    }
}

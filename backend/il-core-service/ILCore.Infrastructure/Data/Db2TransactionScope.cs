using System.Data;
using BuildingBlocks.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ILCore.Infrastructure.Data;

public class Db2TransactionScope : IDb2TransactionScope
{
    private readonly IDbConnection _connection;
    public IDbTransaction Transaction { get; }

    public Db2TransactionScope(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Server=localhost;Database=ILSystem;Trusted_Connection=True;TrustServerCertificate=True;";
            
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        Transaction = _connection.BeginTransaction();
    }

    public void Commit()
    {
        Transaction.Commit();
    }

    public void Rollback()
    {
        Transaction.Rollback();
    }

    public void Dispose()
    {
        Transaction?.Dispose();
        _connection?.Dispose();
    }
}

public class CoreDbConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public CoreDbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection") 
            ?? "Server=localhost;Database=ILSystem;Trusted_Connection=True;TrustServerCertificate=True;";
        return new SqlConnection(connectionString);
    }
}

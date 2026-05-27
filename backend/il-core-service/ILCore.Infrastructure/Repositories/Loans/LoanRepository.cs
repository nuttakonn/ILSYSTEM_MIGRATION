using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using BuildingBlocks.Data;
using ILCore.Application.Loans;
using ILCore.Domain.Entities.Loans;

namespace ILCore.Infrastructure.Repositories.Loans;

public class LoanRepository : ILoanRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public LoanRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateDraftAsync(LoanApplication loan, IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        var sql = @"
            INSERT INTO LoanApplications (ApplicationNumber, PrimaryCustomerId, ProductId, RequestedAmount, Status, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@ApplicationNumber, @PrimaryCustomerId, @ProductId, @RequestedAmount, @Status, @CreatedAt)";
        
        var connection = transaction?.Connection ?? _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, loan, transaction);
    }

    public async Task<LoanApplication?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM LoanApplications WHERE Id = @Id";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<LoanApplication>(sql, new { Id = id });
    }

    public async Task UpdateAsync(LoanApplication loan, IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        var sql = @"
            UPDATE LoanApplications 
            SET PrimaryCustomerId = @PrimaryCustomerId, ProductId = @ProductId, RequestedAmount = @RequestedAmount, Status = @Status
            WHERE Id = @Id";
        
        var connection = transaction?.Connection ?? _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, loan, transaction);
    }

    public Task<string> GenerateApplicationNumberAsync(IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        // Mock generation logic. In real DB2, this might call a SEQUENCE or SP.
        return Task.FromResult($"APP-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}");
    }
}

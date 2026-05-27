using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using BuildingBlocks.Data;
using ILCore.Application.Customers;
using ILCore.Domain.Entities;

namespace ILCore.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CustomerRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateAsync(Customer customer, IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        var sql = @"
            INSERT INTO Customers (CitizenId, FirstNameTh, LastNameTh, FirstNameEn, LastNameEn, DateOfBirth, PrimaryPhone, IsActive, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@CitizenId, @FirstNameTh, @LastNameTh, @FirstNameEn, @LastNameEn, @DateOfBirth, @PrimaryPhone, @IsActive, @CreatedAt)";
        
        var connection = transaction?.Connection ?? _connectionFactory.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, customer, transaction);
    }

    public async Task<Customer?> GetByCitizenIdAsync(string citizenId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM Customers WHERE CitizenId = @CitizenId";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { CitizenId = citizenId });
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM Customers WHERE Id = @Id";
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { Id = id });
    }

    public async Task<(IEnumerable<Customer> Items, int TotalCount)> SearchAsync(string? searchTerm, int page, int pageSize, CancellationToken ct = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        var whereClause = string.IsNullOrEmpty(searchTerm) ? "" : "WHERE FirstNameTh LIKE @Search OR LastNameTh LIKE @Search OR CitizenId LIKE @Search";
        var countSql = $"SELECT COUNT(1) FROM Customers {whereClause}";
        
        var dataSql = $@"
            SELECT * FROM Customers 
            {whereClause}
            ORDER BY Id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var parameters = new { 
            Search = $"%{searchTerm}%", 
            Offset = (page - 1) * pageSize, 
            PageSize = pageSize 
        };

        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
        var items = await connection.QueryAsync<Customer>(dataSql, parameters);

        return (items, totalCount);
    }

    public async Task UpdateAsync(Customer customer, IDbTransaction? transaction = null, CancellationToken ct = default)
    {
        var sql = @"
            UPDATE Customers 
            SET FirstNameTh = @FirstNameTh, LastNameTh = @LastNameTh, FirstNameEn = @FirstNameEn, LastNameEn = @LastNameEn, PrimaryPhone = @PrimaryPhone
            WHERE Id = @Id";
        
        var connection = transaction?.Connection ?? _connectionFactory.CreateConnection();
        await connection.ExecuteAsync(sql, customer, transaction);
    }
}

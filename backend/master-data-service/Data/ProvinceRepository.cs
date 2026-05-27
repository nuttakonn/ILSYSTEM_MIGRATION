using System.Data;
using Dapper;
using BuildingBlocks.Data;
using MasterData.API.Features.Provinces;

namespace MasterData.API.Data;

public class ProvinceRepository : IProvinceRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public ProvinceRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<IEnumerable<ProvinceDto>> GetAllAsync()
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        const string sql = "SELECT Id, Code, NameTh, NameEn, IsActive FROM Provinces";
        return await connection.QueryAsync<ProvinceDto>(sql);
    }

    public async Task<ProvinceDto?> GetByIdAsync(int id)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        const string sql = "SELECT Id, Code, NameTh, NameEn, IsActive FROM Provinces WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<ProvinceDto>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(string code, string nameTh, string nameEn, bool isActive)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO Provinces (Code, NameTh, NameEn, IsActive)
            VALUES (@Code, @NameTh, @NameEn, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        return await connection.ExecuteScalarAsync<int>(sql, new { Code = code, NameTh = nameTh, NameEn = nameEn, IsActive = isActive });
    }

    public async Task UpdateAsync(int id, string code, string nameTh, string nameEn, bool isActive)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        const string sql = @"
            UPDATE Provinces
            SET Code = @Code, NameTh = @NameTh, NameEn = @NameEn, IsActive = @IsActive
            WHERE Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = id, Code = code, NameTh = nameTh, NameEn = nameEn, IsActive = isActive });
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = _dbConnectionFactory.CreateConnection();
        const string sql = "DELETE FROM Provinces WHERE Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = id });
    }
}

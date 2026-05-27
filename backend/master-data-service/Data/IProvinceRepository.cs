using MasterData.API.Features.Provinces;

namespace MasterData.API.Data;

public interface IProvinceRepository
{
    Task<IEnumerable<ProvinceDto>> GetAllAsync();
    Task<ProvinceDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(string code, string nameTh, string nameEn, bool isActive);
    Task UpdateAsync(int id, string code, string nameTh, string nameEn, bool isActive);
    Task DeleteAsync(int id);
}

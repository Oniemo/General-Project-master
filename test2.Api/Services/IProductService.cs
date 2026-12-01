using test2.Shared.Dtos;

namespace test2.Api.Services
{
    public interface IProductService
    {
        Task ClearAsync();
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(SaveProductDto dto);
        Task<bool> UpdateAsync(int id, SaveProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

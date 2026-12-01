using System.Collections.Generic;
using System.Threading.Tasks;
using test2.Shared.Dtos;

namespace test2.Services
{
    public interface IProductApiService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> CreateAsync(SaveProductDto dto);
        Task UpdateAsync(int id, SaveProductDto dto);
        Task DeleteAsync(int id);
        Task ClearAsync();
    }
}
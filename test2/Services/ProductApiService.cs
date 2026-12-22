using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using test2.Shared.Dtos;

namespace test2.Services
{
    public class ProductApiService : IProductApiService
    {
       
        private const string Endpoint = "api/products";

        private readonly HttpClient _http;

        public ProductApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<ProductDto>>(Endpoint) ?? new();
        }

        public async Task<ProductDto?> CreateAsync(SaveProductDto dto)
        {
            var response = await _http.PostAsJsonAsync(Endpoint, dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }

        public async Task UpdateAsync(int id, SaveProductDto dto)
        {
            var response = await _http.PutAsJsonAsync($"{Endpoint}/{id}", dto);
            response.EnsureSuccessStatusCode();
        }

                public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            return await _http.GetFromJsonAsync<List<CategoryDto>>("api/categories") ?? new();
        }

        public async Task<CategoryDto?> CreateCategoryAsync(string name)
        {
            var response = await _http.PostAsJsonAsync("api/categories", new CategoryDto { Name = name });
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CategoryDto>();
        }
            public async Task DeleteCategoryAsync(string name)
        {
            var response = await _http.DeleteAsync($"api/categories?name={System.Uri.EscapeDataString(name)}");
            response.EnsureSuccessStatusCode();
        }

        public async Task ClearAsync()
        {
            var response = await _http.DeleteAsync(Endpoint);
            response.EnsureSuccessStatusCode();
        }
        public async Task DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"{Endpoint}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}

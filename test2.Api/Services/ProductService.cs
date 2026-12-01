using Microsoft.EntityFrameworkCore;
using test2.Api.Data;
using test2.Api.Entities;
using test2.Shared.Dtos;

namespace test2.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly DataContext _context;

        public ProductService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _context.Products.AsNoTracking().ToListAsync();
            return products.Select(ToDto).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return null;

            return ToDto(product);
        }

        public async Task<ProductDto> CreateAsync(SaveProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Addres = dto.Addres,
                Price = dto.Price,
                Status = dto.Status,
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return ToDto(product);
        }

        public async Task<bool> UpdateAsync(int id, SaveProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.Name = dto.Name;
            product.Category = dto.Category;
            product.Addres = dto.Addres;
            product.Price = dto.Price;
            product.Status = dto.Status;
            

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }
        

        public async Task ClearAsync()
        {
            await _context.Products.ExecuteDeleteAsync();
            await _context.Database.ExecuteSqlRawAsync(
        "DELETE FROM sqlite_sequence WHERE name = 'Products'");
        }
        private static ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Addres = product.Addres,
                Price = product.Price,
                Status = product.Status,
            };
        }
    }
}

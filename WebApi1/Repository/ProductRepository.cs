using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApi.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        /*public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }*/

        public async Task UpdateAsync(Product product)
        {
            var existingProduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == product.Id);
            if (existingProduct == null)
            {
                return; // Return null if product doesn't exist
            }

            // Update only necessary fields
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            

            await _context.SaveChangesAsync();
            //return existingProduct;
        }


        public async Task DeleteAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}

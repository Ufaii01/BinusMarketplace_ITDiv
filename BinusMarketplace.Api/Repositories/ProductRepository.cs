using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext context;

        public ProductRepository(AppDbContext context)
        {
            this.context = context;
        }

        private IQueryable<Product> AvailableProducts(string? search, int excludeUserId)
        {
            var query = context.Products
                .Where(p => !p.IsSold && p.SellerId != excludeUserId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            return query;
        }

        private IQueryable<Product> MyProducts(int userId, string? search)
        {
            var query = context.Products
                .Where(p => p.SellerId == userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            return query;
        }

        public async Task<int> CountAvailable(string? search, int excludeUserId)
        {
            return await AvailableProducts(search, excludeUserId).CountAsync();
        }

        public async Task<List<Product>> GetAvailable(string? search, int excludeUserId, int skip, int take)
        {
            return await AvailableProducts(search, excludeUserId)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> CountByUser(int userId, string? search)
        {
            return await MyProducts(userId, search).CountAsync();
        }

        public async Task<List<Product>> GetByUser(int userId, string? search, int skip, int take)
        {
            return await MyProducts(userId, search)
                .Include(p => p.Images)
                .OrderBy(p => p.IsSold)
                .ThenByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<Product?> FindById(int productId)
        {
            return await context.Products
                .Include(p => p.Images)
                .Include(p => p.Seller)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        public async Task Add(Product product)
        {
            await context.Products.AddAsync(product);
        }

        public void Remove(Product product)
        {
            context.Products.Remove(product);
        }

        public async Task Save()
        {
            await context.SaveChangesAsync();
        }
    }
}
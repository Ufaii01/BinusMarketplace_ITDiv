using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        private IQueryable<Product> AvailableProducts(string? search, int excludeUserId)
        {
            var query = _context.Products
                .Where(p => !p.IsSold && p.SellerId != excludeUserId);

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
    }
}
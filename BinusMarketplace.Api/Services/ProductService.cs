using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services
{
    public class ProductService
    {
        private const int MaxCatalogData = 30;

        private readonly ProductRepository _productRepository;

        public ProductService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<PagedResult<ProductCardResponse>>> GetProduct(ProductQuery query, int userId)
        {
            var search = query.Search?.Trim();

            var totalInDb = await _productRepository.CountAvailable(search, userId);
            var total = Math.Min(totalInDb, MaxCatalogData);

            var skip = (query.Page - 1) * query.PageSize;
            var take = Math.Max(0, Math.Min(query.PageSize, MaxCatalogData - skip));

            var products = take > 0
                ? await _productRepository.GetAvailable(search, userId, skip, take)
                : new List<Product>();

            var items = products.Select(p => new ProductCardResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ThumbnailUrl = p.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.ImagePath)
                    .FirstOrDefault(),
                IsSold = p.IsSold,
                CreatedAt = p.CreatedAt
            }).ToList();

            return new ApiResponse<PagedResult<ProductCardResponse>>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil produk",
                Data = new PagedResult<ProductCardResponse>
                {
                    Items = items,
                    Page = query.Page,
                    PageSize = query.PageSize,
                    TotalItems = total,
                    TotalPages = (int)Math.Ceiling(total / (double)query.PageSize)
                }
            };
        }
    }
}
using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services
{
    public class ProductService
    {
        private const int MaxCatalogData = 30;
        private const int MaxPreviewLength = 150;

        private readonly ProductRepository productRepository;

        public ProductService(ProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName).ToLowerInvariant();
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return "/uploads/" + uniqueFileName;
        }

        private void DeleteImageFile(string imagePath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private static ProductCardResponse ToCard(Product p)
        {
            return new ProductCardResponse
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
            };
        }

        private static List<ProductImageResponse> ToImages(Product product)
        {
            return product.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => new ProductImageResponse
                {
                    Id = i.Id,
                    Url = i.ImagePath
                })
                .ToList();
        }

        private static PagedResult<ProductCardResponse> ToPagedResult(List<Product> products, int totalInDb, ProductQuery query)
        {
            var total = Math.Min(totalInDb, MaxCatalogData);

            return new PagedResult<ProductCardResponse>
            {
                Items = products.Select(ToCard).ToList(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling(total / (double)query.PageSize)
            };
        }

        private static (int Skip, int Take) GetSkipTake(ProductQuery query)
        {
            var skip = (query.Page - 1) * query.PageSize;
            var take = Math.Max(0, Math.Min(query.PageSize, MaxCatalogData - skip));
            return (skip, take);
        }

        public async Task<ApiResponse<PagedResult<ProductCardResponse>>> GetProduct(ProductQuery query, int userId)
        {
            var search = query.Search?.Trim();
            var (skip, take) = GetSkipTake(query);

            var totalInDb = await productRepository.CountAvailable(search, userId);

            var products = take > 0
                ? await productRepository.GetAvailable(search, userId, skip, take)
                : new List<Product>();

            return new ApiResponse<PagedResult<ProductCardResponse>>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil produk",
                Data = ToPagedResult(products, totalInDb, query)
            };
        }

        public async Task<ApiResponse<PagedResult<ProductCardResponse>>> GetMyProduct(ProductQuery query, int userId)
        {
            var search = query.Search?.Trim();
            var (skip, take) = GetSkipTake(query);

            var totalInDb = await productRepository.CountByUser(userId, search);

            var products = take > 0
                ? await productRepository.GetByUser(userId, search, skip, take)
                : new List<Product>();

            return new ApiResponse<PagedResult<ProductCardResponse>>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil produk milik Anda",
                Data = ToPagedResult(products, totalInDb, query)
            };
        }

        public async Task<ApiResponse<ProductDetailResponse>> GetDetail(int id, int userId)
        {
            var product = await productRepository.FindById(id);
            if (product == null || (product.IsSold && product.SellerId != userId))
            {
                return new ApiResponse<ProductDetailResponse>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            var isOwner = product.SellerId == userId;

            var response = new ProductDetailResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                IsSold = product.IsSold,
                IsOwner = isOwner,
                CreatedAt = product.CreatedAt,
                Images = ToImages(product),
                Seller = isOwner ? null : new SellerInfoResponse
                {
                    Id = product.Seller.Id,
                    Name = $"{product.Seller.FirstName} {product.Seller.LastName}".Trim(),
                    AvatarUrl = product.Seller.ProfilePhotoPath,
                    LastLoginAt = product.Seller.LastLoginAt
                }
            };

            return new ApiResponse<ProductDetailResponse>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil detail produk",
                Data = response
            };
        }

        public async Task<ApiResponse<ProductDetailResponse>> Create(CreateProductRequest req, int sellerId)
        {
            var product = new Product
            {
                Name = req.Name.Trim(),
                Description = req.Description.Trim(),
                Price = req.Price!.Value,
                IsSold = false,
                CreatedAt = DateTime.UtcNow,
                SellerId = sellerId
            };

            int sortOrder = 1;
            foreach (var image in req.Images)
            {
                product.Images.Add(new ProductImage
                {
                    ImagePath = await SaveImageAsync(image),
                    SortOrder = sortOrder++
                });
            }

            await productRepository.Add(product);
            await productRepository.Save();

            var response = new ProductDetailResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                IsSold = product.IsSold,
                IsOwner = true,
                CreatedAt = product.CreatedAt,
                Images = ToImages(product)
            };

            return new ApiResponse<ProductDetailResponse>
            {
                StatusCode = 201,
                Message = "Produk berhasil dibuat",
                Data = response
            };
        }

        public async Task<ApiResponse<ProductDetailResponse>> Update(int id, UpdateProductRequest req, int sellerId)
        {
            var product = await productRepository.FindById(id);
            if (product == null)
            {
                return new ApiResponse<ProductDetailResponse>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            if (product.SellerId != sellerId)
            {
                return new ApiResponse<ProductDetailResponse>
                {
                    StatusCode = 403,
                    Message = "Anda tidak memiliki izin untuk mengubah produk ini"
                };
            }

            var ownImageIds = product.Images.Select(i => i.Id).ToList();
            if (req.KeepImageIds.Any(imageId => !ownImageIds.Contains(imageId)))
            {
                return new ApiResponse<ProductDetailResponse>
                {
                    StatusCode = 400,
                    Message = "Foto yang dipilih tidak valid"
                };
            }

            product.Name = req.Name.Trim();
            product.Description = req.Description.Trim();
            product.Price = req.Price!.Value;
            product.UpdatedAt = DateTime.UtcNow;

            var imagesToRemove = product.Images
                .Where(i => !req.KeepImageIds.Contains(i.Id))
                .ToList();

            foreach (var image in imagesToRemove)
            {
                DeleteImageFile(image.ImagePath);
                product.Images.Remove(image);
            }

            var sortOrder = product.Images
                .Select(i => i.SortOrder)
                .DefaultIfEmpty(0)
                .Max() + 1;

            foreach (var image in req.NewImages)
            {
                product.Images.Add(new ProductImage
                {
                    ImagePath = await SaveImageAsync(image),
                    SortOrder = sortOrder++
                });
            }

            await productRepository.Save();

            var response = new ProductDetailResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                IsSold = product.IsSold,
                IsOwner = true,
                CreatedAt = product.CreatedAt,
                Images = ToImages(product)
            };

            return new ApiResponse<ProductDetailResponse>
            {
                StatusCode = 200,
                Message = "Produk berhasil diperbarui",
                Data = response
            };
        }

        public async Task<ApiResponse<object>> Delete(int id, int sellerId)
        {
            var product = await productRepository.FindById(id);
            if (product == null)
            {
                return new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            if (product.SellerId != sellerId)
            {
                return new ApiResponse<object>
                {
                    StatusCode = 403,
                    Message = "Anda tidak memiliki izin untuk menghapus produk ini"
                };
            }

            foreach (var image in product.Images)
            {
                DeleteImageFile(image.ImagePath);
            }

            productRepository.Remove(product);
            await productRepository.Save();

            return new ApiResponse<object>
            {
                StatusCode = 200,
                Message = "Produk berhasil dihapus"
            };
        }

        public async Task<ApiResponse<object>> MarkAsSold(int id, int sellerId)
        {
            var product = await productRepository.FindById(id);
            if (product == null)
            {
                return new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            if (product.SellerId != sellerId)
            {
                return new ApiResponse<object>
                {
                    StatusCode = 403,
                    Message = "Anda tidak memiliki izin untuk mengubah produk ini"
                };
            }

            product.IsSold = true;
            product.UpdatedAt = DateTime.UtcNow;
            await productRepository.Save();

            return new ApiResponse<object>
            {
                StatusCode = 200,
                Message = "Produk berhasil ditandai sebagai terjual"
            };
        }

        public async Task<ApiResponse<List<CommentResponse>>> GetComments(int productId, int userId)
        {
            var product = await productRepository.FindById(productId);
            if (product == null || (product.IsSold && product.SellerId != userId))
            {
                return new ApiResponse<List<CommentResponse>>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            var comments = product.Comments
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CommentResponse
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserName = $"{c.User.FirstName} {c.User.LastName}".Trim(),
                    AvatarUrl = c.User.ProfilePhotoPath,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt
                })
                .ToList();

            return new ApiResponse<List<CommentResponse>>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil komentar",
                Data = comments
            };
        }

        public async Task<ApiResponse<CommentResponse>> AddComment(int productId, CreateCommentRequest req, int userId)
        {
            var product = await productRepository.FindById(productId);
            if (product == null || (product.IsSold && product.SellerId != userId))
            {
                return new ApiResponse<CommentResponse>
                {
                    StatusCode = 404,
                    Message = "Produk tidak ditemukan"
                };
            }

            var text = req.Text!.Trim();

            var comment = new Comment
            {
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };
            product.Comments.Add(comment);

            if (product.SellerId != userId)
            {
                product.Notifications.Add(new Notification
                {
                    RecipientId = product.SellerId,
                    SenderId = userId,
                    MessagePreview = text.Length > MaxPreviewLength
                        ? text.Substring(0, MaxPreviewLength - 3) + "..."
                        : text,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await productRepository.Save();

            return new ApiResponse<CommentResponse>
            {
                StatusCode = 201,
                Message = "Komentar berhasil ditambahkan",
                Data = new CommentResponse
                {
                    Id = comment.Id,
                    UserId = comment.UserId,
                    Text = comment.Text,
                    CreatedAt = comment.CreatedAt
                }
            };
        }
    }
}
using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services
{
    public class ProfileService
    {
        private readonly UserRepository userRepository;

        public ProfileService(UserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        private static ProfileResponse ToResponse(User user)
        {
            return new ProfileResponse
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                BirthDate = user.BirthDate,
                ProfilePhotoUrl = user.ProfilePhotoPath
            };
        }

        private async Task<string> SavePhotoAsync(IFormFile photo)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName).ToLowerInvariant();
            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            return "/uploads/profiles/" + fileName;
        }

        private void DeletePhotoFile(string photoPath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", photoPath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public async Task<ApiResponse<ProfileResponse>> GetProfile(int userId)
        {
            var user = await userRepository.FindById(userId);
            if (user == null)
            {
                return new ApiResponse<ProfileResponse>
                {
                    StatusCode = 404,
                    Message = "Pengguna tidak ditemukan"
                };
            }

            return new ApiResponse<ProfileResponse>
            {
                StatusCode = 200,
                Message = "Berhasil mengambil profil",
                Data = ToResponse(user)
            };
        }

        public async Task<ApiResponse<ProfileResponse>> UpdateProfile(int userId, UpdateProfileRequest req)
        {
            var user = await userRepository.FindById(userId);
            if (user == null)
            {
                return new ApiResponse<ProfileResponse>
                {
                    StatusCode = 404,
                    Message = "Pengguna tidak ditemukan"
                };
            }

            user.FirstName = req.FirstName.Trim();
            user.LastName = req.LastName?.Trim();
            user.PhoneNumber = req.PhoneNumber.Trim();
            user.Address = req.Address.Trim();

            if (req.Photo != null)
            {
                if (!string.IsNullOrEmpty(user.ProfilePhotoPath))
                {
                    DeletePhotoFile(user.ProfilePhotoPath);
                }
                user.ProfilePhotoPath = await SavePhotoAsync(req.Photo);
            }

            await userRepository.Save();

            return new ApiResponse<ProfileResponse>
            {
                StatusCode = 200,
                Message = "Profil berhasil diperbarui",
                Data = ToResponse(user)
            };
        }

        public async Task<ApiResponse<object>> UpdatePassword(int userId, ChangePasswordRequest req)
        {
            var user = await userRepository.FindById(userId);
            if (user == null)
            {
                return new ApiResponse<object>
                {
                    StatusCode = 404,
                    Message = "Pengguna tidak ditemukan"
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash))
            {
                return new ApiResponse<object>
                {
                    StatusCode = 400,
                    Message = "Password lama salah"
                };
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            await userRepository.Save();

            return new ApiResponse<object>
            {
                StatusCode = 200,
                Message = "Password berhasil diubah"
            };
        }
    }
}
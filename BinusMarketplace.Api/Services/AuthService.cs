using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Models;
using BinusMarketplace.Api.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BinusMarketplace.Api.Services
{
    public class AuthService
    {
        private readonly UserRepository userRepository;
        private readonly IConfiguration config;

        public AuthService(UserRepository userRepository, IConfiguration config)
        {
            this.userRepository = userRepository;
            this.config = config;
        }

        public async Task<ApiResponse<RegisterResponse>> Register(RegisterRequest req)
        {
            var username = req.Username.Trim();

            var checkUsername = await userRepository.FindByUsername(username);

            if (checkUsername != null)
            {
                return new ApiResponse<RegisterResponse>
                {
                    StatusCode = 409,
                    Message = "Username telah digunakan, silahkan pilih yang lain"
                };
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.Password);

            var newUser = await userRepository.Register(new User
            {
                Username = username,
                PasswordHash = hashedPassword,
                FirstName = req.FirstName.Trim(),
                LastName = req.LastName.Trim(),
                PhoneNumber = req.PhoneNumber.Trim(),
                BirthDate = req.BirthDate!.Value,
                Role = "User",
                CreatedAt = DateTime.UtcNow,
            });

            return new ApiResponse<RegisterResponse>
            {
                StatusCode = 201,
                Message = "Registrasi berhasil!",
                Data = new RegisterResponse
                {
                    Id = newUser.Id,
                    Username = newUser.Username,
                }
            };
        }

        public async Task<ApiResponse<LoginResponse>> Login(LoginRequest req)
        {
            var user = await userRepository.FindByUsername(req.Username.Trim());

            if (user != null && user.LockoutUntil != null && user.LockoutUntil > DateTime.UtcNow)
            {
                return new ApiResponse<LoginResponse>
                {
                    StatusCode = 429,
                    Message = "Terlalu banyak percobaan, coba lagi nanti"
                };
            }

            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                if (user != null)
                {
                    user.FailedLoginCount++;

                    if (user.FailedLoginCount >= 5)
                    {
                        user.FailedLoginCount = 0;
                        user.LockoutUntil = DateTime.UtcNow.AddMinutes(5);
                        await userRepository.Save();

                        return new ApiResponse<LoginResponse>
                        {
                            StatusCode = 429,
                            Message = "Terlalu banyak percobaan, coba lagi nanti"
                        };
                    }

                    await userRepository.Save();
                }

                return new ApiResponse<LoginResponse>
                {
                    StatusCode = 401,
                    Message = "Username atau password salah"
                };
            }

            user.FailedLoginCount = 0;
            user.LockoutUntil = null;
            user.LastLoginAt = DateTime.UtcNow;
            await userRepository.Save();

            var jwt = config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = DateTime.UtcNow.AddMinutes(int.Parse(jwt["DurationMinutes"] ?? "60"));

            var claims = new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim("username", user.Username),
                new Claim("role", user.Role)
            };

            var jwtToken = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            return new ApiResponse<LoginResponse>
            {
                StatusCode = 200,
                Message = "Login berhasil",
                Data = new LoginResponse
                {
                    Token = token,
                    ExpiresAt = expiresAt,
                    UserId = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    Role = user.Role,
                    ProfilePhotoUrl = user.ProfilePhotoPath
                }
            };
        }
    }
}

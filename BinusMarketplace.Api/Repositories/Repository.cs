using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext context;

        public UserRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<User?> FindByUsername(string username)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> FindById(int userId)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User> Register(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task Save()
        {
            await context   .SaveChangesAsync();
        }
    }
}
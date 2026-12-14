using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories
{
    public class NotificationRepository
    {
        private readonly AppDbContext context;

        public NotificationRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Notification>> GetNotifications(int userId)
        {
            return await context.Notifications
                .Include(n => n.Sender)
                .Include(n => n.Product)
                .Where(n => n.RecipientId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Notification>> GetUnread(int userId)
        {
            return await context.Notifications
                .Where(n => n.RecipientId == userId && !n.IsRead)
                .ToListAsync();
        }

        public async Task<Notification?> GetNotificationById(int notificationId)
        {
            return await context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId);
        }

        public async Task Save()
        {
            await context.SaveChangesAsync();
        }
    }
}
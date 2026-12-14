using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services
{
    public class NotificationService
    {
        private readonly NotificationRepository notificationRepository;

        public NotificationService(NotificationRepository notificationRepository)
        {
            this.notificationRepository = notificationRepository;
        }

        public async Task<ApiResponse<List<NotificationResponse>>> GetNotifications(int userId)
        {
            var notifications = await notificationRepository.GetNotifications(userId);

            var data = notifications.Select(n => new NotificationResponse
            {
                Id = n.Id,
                ProductId = n.ProductId,
                ProductName = n.Product.Name,
                SenderName = $"{n.Sender.FirstName} {n.Sender.LastName}".Trim(),
                SenderAvatarUrl = n.Sender.ProfilePhotoPath,
                MessagePreview = n.MessagePreview,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();

            return new ApiResponse<List<NotificationResponse>>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Berhasil mengambil notifikasi",
                Data = data
            };
        }

        public async Task<ApiResponse<object>> MarkAsRead(int notificationId, int userId)
        {
            var notification = await notificationRepository.GetNotificationById(notificationId);

            if (notification == null || notification.RecipientId != userId)
            {
                return new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Notifikasi tidak ditemukan"
                };
            }

            notification.IsRead = true;
            await notificationRepository.Save();

            return new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Notifikasi ditandai sudah dibaca"
            };
        }

        public async Task<ApiResponse<object>> MarkAllAsRead(int userId)
        {
            var notifications = await notificationRepository.GetUnread(userId);

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await notificationRepository.Save();

            return new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Semua notifikasi ditandai sudah dibaca"
            };
        }
    }
}
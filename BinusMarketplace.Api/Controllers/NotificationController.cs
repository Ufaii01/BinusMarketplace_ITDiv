using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BinusMarketplace.Api.Services;

namespace BinusMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/v1/notifications")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService notificationService;
        public NotificationController(NotificationService notificationService)
        {
            this.notificationService = notificationService;
        }
        private int GetUserId()
        {
            return int.Parse(User.FindFirst("id")!.Value);
        }

        [HttpGet]
        public async Task<ActionResult> GetNotifications()
        {
            var result = await notificationService.GetNotifications(GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{id:int}/read")]
        public async Task<ActionResult> MarkAsRead([FromRoute] int id)
        {
            var result = await notificationService.MarkAsRead(id, GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("read-all")]
        public async Task<ActionResult> MarkAllAsRead()
        {
            var result = await notificationService.MarkAllAsRead(GetUserId());
            return StatusCode(result.StatusCode, result);
        }
    }
}

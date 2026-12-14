using BinusMarketplace.Api.DTOs;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/v1/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly ProfileService profileService;

        public ProfileController(ProfileService profileService)
        {
            this.profileService = profileService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("id")!.Value);
        }

        [HttpGet]
        public async Task<ActionResult> GetProfile()
        {
            var result = await profileService.GetProfile(GetUserId());
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateProfile([FromForm] UpdateProfileRequest req)
        {
            var result = await profileService.UpdateProfile(GetUserId(), req);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("password")]
        public async Task<ActionResult> UpdatePassword([FromBody] ChangePasswordRequest req)
        {
            var result = await profileService.UpdatePassword(GetUserId(), req);
            return StatusCode(result.StatusCode, result);
        }
    }
}
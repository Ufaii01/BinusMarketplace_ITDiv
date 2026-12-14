using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using BinusMarketplace.Api.Services;
using BinusMarketplace.Api.DTOs;

namespace BinusMarketplace.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]

    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost ("Register")]
        public async Task<ActionResult> Register([FromBody] RegisterRequest req)
        {
            var result = await _authService.Register(req);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost ("Login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest req)
        {
            var result = await _authService.Login(req);
            return StatusCode(result.StatusCode, result);
        }
    }
}

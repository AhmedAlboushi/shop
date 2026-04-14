
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.Auth;
using Shop.Core.Interfaces.IServices;
using System.Security.Claims;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]

        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {

            var responseDto = await _authService.LoginAsync(request);

            return Ok(responseDto);
        }


        [HttpPost("register")]

        public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            var responseDto = await _authService.RegisterAsync(request);

            return Ok(responseDto);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {

            var responseDto = await _authService.RefreshTokenAsync(request);

            return Ok(responseDto);
        }


        [HttpPost("logout")]

        public async Task<ActionResult> Logout([FromBody]LogoutRequestDto request)
        {

            await _authService.LogoutAsync(request);

            return NoContent();
        }
    }
}

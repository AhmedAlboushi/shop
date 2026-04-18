
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.Auth;
using Shop.Core.Interfaces.IServices;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPost("login")]

        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {

            var responseDto = await _authService.LoginAsync(request);

            return Ok(responseDto);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]


        [HttpPost("register")]

        public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            var responseDto = await _authService.RegisterAsync(request);

            return Ok(responseDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        [HttpPost("refresh-token")]
        public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {

            var responseDto = await _authService.RefreshTokenAsync(request);

            return Ok(responseDto);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]

        [HttpPost("logout")]

        public async Task<ActionResult> Logout([FromBody]LogoutRequestDto request)
        {

            await _authService.LogoutAsync(request);

            return NoContent();
        }
    }
}

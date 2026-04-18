using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Interfaces.IServices;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ICollection<UserDto>>> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize=20)
        {
            var usersDto = await _userService.GetAllUsersAsync(page,pageSize);


            return Ok(usersDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]        
        [HttpGet("{userId}")]

        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] int userId)
        {
            var requestUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var userDto = await _userService.GetUserByIdAsync(requestUserId,userId);

            return Ok(userDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-email")]

        public async Task<ActionResult<UserDto>> GetUserByEmail([FromQuery] string email)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));


            var userDto = await _userService.GetUserByEmailAsync(userId,email);

            return Ok(userDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-username")]
        public async Task<ActionResult<UserDto>> GetUserByUsername([FromQuery] string username)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var userDto = await _userService.GetUserByUsernameAsync(userId, username);

            return Ok(userDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpPut("{userId}")]

        public async Task<ActionResult> UpdateUser([FromRoute] int userId,[FromBody] UpdateUserDto userDto)
        {
            var requestUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));


            await _userService.UpdateUserAsync(requestUserId,userId, userDto);
 

            return NoContent();
        }
    }
}

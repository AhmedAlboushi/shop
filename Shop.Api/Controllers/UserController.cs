using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Interfaces.IServices;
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


        [HttpGet]
        public async Task<ActionResult<ICollection<UserDto>>> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize=20)
        {
            var usersDto = await _userService.GetAllUsersAsync(page,pageSize);


            return Ok(usersDto);
        }



        [HttpGet("{userId}")]

        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] int userId)
        {
            var userDto = await _userService.GetUserByIdAsync(userId);

            return Ok(userDto);
        }

        [HttpGet("by-email")]

        public async Task<ActionResult<UserDto>> GetUserByEmail([FromQuery] string email)
        {
            var userDto = await _userService.GetUserByEmailAsync(email);

            return Ok(userDto);
        }

        [HttpGet("by-username")]
        public async Task<ActionResult<UserDto>> GetUserByUsername([FromQuery] string username)
        {
            var userDto = await _userService.GetUserByUsernameAsync(username);

            return Ok(userDto);
        }

        [HttpPost]

        public async Task<ActionResult> CreateUser(CreateUserDto userDto)
        {
           var createdUser = await _userService.CreateUserAsync(userDto);

            return CreatedAtAction(nameof(GetUserById), new { userId = createdUser.UserId }, createdUser);
        }

        [HttpPut("{userId}")]

        public async Task<ActionResult> UpdateUser(int userId,UpdateUserDto userDto)
        {
        var updatedUser =  await _userService.UpdateUserAsync(userId, userDto);


            return Ok(updatedUser);
        }
    }
}

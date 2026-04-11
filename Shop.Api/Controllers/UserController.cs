using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.User;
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
        public async Task<ActionResult<ICollection<UserDto>>> GetAllUsers()
        {
            var usersDto = await _userService.GetAllUsersAsync();


            return Ok(usersDto);
        }
    }
}

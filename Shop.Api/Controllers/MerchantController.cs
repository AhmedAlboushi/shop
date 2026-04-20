using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.Merchant;
using Shop.Core.Interfaces.IServices;
using System.Security.Claims;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantController : ControllerBase
    {
        private readonly IMerchantService _merchantService;
        public MerchantController(IMerchantService merchantService)
        {
            _merchantService = merchantService;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)] 
        
        [Authorize]
        [HttpGet("{merchantId}")]

        public async Task<ActionResult<MerchantDto>> GetById([FromRoute] int merchantId)
        {
            var merchantDto = await _merchantService.GetByIdAsync(merchantId);

            return Ok(merchantDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize]
        [HttpGet]

        public async Task<ActionResult<ICollection<MerchantDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var merchantDtos = await _merchantService.GetAllAsync(page, pageSize);

            return Ok(merchantDtos);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-email")]

        public async Task<ActionResult<MerchantDto>> GetByEmail([FromQuery] string email)
        {
            var merchantDto = await _merchantService.GetByEmailAsync(email);

            return Ok(merchantDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-company-name")]

        public async Task<ActionResult<MerchantDto>> GetByCompanyName([FromQuery] string companyName)
        {
            var merchantDto = await _merchantService.GetByCompanyNameAsync(companyName);

            return Ok(merchantDto);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<ActionResult> CreateMerchant([FromBody] CreateMerchantDto merchantDto)
        {
           var createdMerchantDto = await _merchantService.CreateMerchantAsync(merchantDto);

            return CreatedAtAction(
                 nameof(GetById),
                 new { merchantId = createdMerchantDto.MerchantId },
                 createdMerchantDto
             );
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles = "Admin,Merchant")]
        [HttpPut("{merchantId}/disable")]

        public async Task<ActionResult> DisableMerchant([FromRoute] int merchantId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            await _merchantService.DisableMerchantAsync(userId, merchantId);

            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles = "Admin,Merchant")]
        [HttpPut("{merchantId}/enable")]

        public async Task<ActionResult> EnableMerchant([FromRoute] int merchantId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            await _merchantService.EnableMerchantAsync(userId, merchantId);

            return NoContent();
        }
    }

}

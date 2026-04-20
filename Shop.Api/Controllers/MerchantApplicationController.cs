using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.MerchantApplication;
using Shop.Core.Interfaces.IServices;
using System.Security.Claims;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantApplicationController : ControllerBase
    {
        private readonly IMerchantApplicationService _merchantApplicationService;
        public MerchantApplicationController(IMerchantApplicationService merchantApplicationService)
        {
            _merchantApplicationService = merchantApplicationService;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles = "Admin")]
        [HttpGet("{merchantApplicationId}")]

        public async Task<ActionResult<MerchantApplicationDto?>> GetById([FromRoute] int merchantApplicationId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var merchantApplication = await _merchantApplicationService.GetByIdAsync(userId, merchantApplicationId);

            return Ok(merchantApplication);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize(Roles ="Admin,Merchant,Customer")]
        [HttpGet("userid/{userId}")]

        public async Task<ActionResult<MerchantApplicationDto?>> GetByUserId([FromRoute] int userId)
        {
            var requestUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var merchantApplication = await _merchantApplicationService.GetByUserIdAsync(requestUserId, userId);

            return Ok(merchantApplication);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize(Roles = "Admin")]
        [HttpGet]

        public async Task<ActionResult<IReadOnlyList<MerchantApplicationDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {

            var merchantApplications = await _merchantApplicationService.GetAllAsync(page, pageSize);

            return Ok(merchantApplications);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize(Roles = "Admin")]
        [HttpGet("approved")]

        public async Task<ActionResult<IReadOnlyList<MerchantApplicationDto>>> GetAllApproved([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {

            var merchantApplications = await _merchantApplicationService.GetAllApprovedAsync(page, pageSize);

            return Ok(merchantApplications);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]

        public async Task<ActionResult<IReadOnlyList<MerchantApplicationDto>>> GetAllPending([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {

            var merchantApplications = await _merchantApplicationService.GetAllPendingAsync(page, pageSize);

            return Ok(merchantApplications);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize(Roles = "Admin")]
        [HttpGet("rejected")]

        public async Task<ActionResult<IReadOnlyList<MerchantApplicationDto>>> GetAllRejected([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {

            var merchantApplications = await _merchantApplicationService.GetAllRejectedAsync(page, pageSize);

            return Ok(merchantApplications);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]


        [Authorize(Roles = "Customer")]
        [HttpPost]

        public async Task<ActionResult<MerchantApplicationDto>> CreateMerchantApplicationAsync([FromBody] CreateMerchantApplicationDto merchantApplicationDto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var createdMerchantApplicationDto = await _merchantApplicationService.CreateMerchantApplicationAsync(userId, merchantApplicationDto);

            return CreatedAtAction(
                nameof(GetById),
                new { merchantApplicationId = createdMerchantApplicationDto.MerchantApplicationId },
                createdMerchantApplicationDto
                );
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]

        [Authorize(Roles ="Admin")]
        [HttpPut("approve/{merchantApplicationId}")]

        public async Task<ActionResult> ApproveMerchantApplication([FromRoute] int merchantApplicationId)
        {

            await _merchantApplicationService.ApproveApplication(merchantApplicationId);

            return NoContent();

        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]

        [Authorize(Roles = "Admin")]
        [HttpPut("reject/{merchantApplicationId}")]

        public async Task<ActionResult> RejectMerchantApplication([FromRoute] int merchantApplicationId)
        {

           await _merchantApplicationService.RejectApplication(merchantApplicationId);

            return NoContent();

        }

    }
}

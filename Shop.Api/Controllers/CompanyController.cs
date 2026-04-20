using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.Dtos.Company;
using Shop.Core.Interfaces.IServices;
using System.Security.Claims;

namespace Shop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;

        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CompanyDto>>> GetAll([FromQuery] int page = 1,[FromQuery] int pageSize = 20)
        {
            var companyDtos = await _companyService.GetAllAsync(page, pageSize);

            return Ok(companyDtos);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("{companyId}")]

        public async Task<ActionResult<CompanyDto>> GetById(int companyId)
        {
            var companyDto = await _companyService.GetByIdAsync(companyId);

            return Ok(companyDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-company-name")]
        public async Task<ActionResult<CompanyDto>> GetByCompanyName([FromQuery] string companyName)
        {
            var companyDto = await _companyService.GetByCompanyNameAsync(companyName);

            return Ok(companyDto);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [Authorize]
        [HttpGet("by-merchant/{merchantId}")]
        public async Task<ActionResult<CompanyDto>> GetByMerchantId([FromRoute] int merchantId)
        {
            var companyDto = await _companyService.GetByMerchantIdAsync(merchantId);

            return Ok(companyDto);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]


        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<ActionResult<CompanyDto>> CreateCompany([FromBody] CreateCompanyDto companyDto)
        {
            var createdCompanyDto = await _companyService.CreateCompanyAsync(companyDto);

            return CreatedAtAction(nameof(GetById), new { companyId = createdCompanyDto.CompanyId }, createdCompanyDto);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        [Authorize(Roles = "Admin,Merchant")]
        [HttpPut("{companyId}")]

        public async Task<ActionResult> UpdateCompany([FromRoute] int companyId,[FromBody] UpdateCompanyDto companyDto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            await _companyService.UpdateCompanyAsync(userId, companyId, companyDto);

            return NoContent();
        }

    }
}

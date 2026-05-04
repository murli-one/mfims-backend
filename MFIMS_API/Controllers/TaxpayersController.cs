using MFIMS_API.DTOs.Texpayer;
using MFIMS_API.Helpers;
using MFIMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MFIMS_API.Controllers
{
    //[Authorize(Roles = "Admin,Clerk")]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaxpayersController : ControllerBase
    {

        private readonly TaxpayerService _service;

        public TaxpayersController(TaxpayerService service)
        {
            _service = service;
        }

        [HttpGet("getAllTaxpayer")]
        public async Task<IActionResult> GetAll()
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.GetAllAsync(municipalityId );

            return Ok(new ApiResponse<IEnumerable<TaxpayerDto>>
            {
                Success = true,
                Message = "Taxpayers fetched",
                Data = result
            });
        }

       
        [HttpPost("createTaxpayer")]
        public async Task<IActionResult> Create(CreateTaxpayerDto dto)
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.CreateAsync(dto, municipalityId);

            return Ok(new ApiResponse<TaxpayerDto>
            {
                Success = true,
                Message = "Taxpayer created",
                Data = result
            });
        }
    }
}

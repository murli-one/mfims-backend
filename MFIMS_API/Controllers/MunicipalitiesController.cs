using MFIMS_API.DTOs.Municipality;
using MFIMS_API.Helpers;
using MFIMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MFIMS_API.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class MunicipalitiesController : ControllerBase
    {

        private readonly MunicipalityService _service;

        public MunicipalitiesController(MunicipalityService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMunicipalityDto dto)
        {
            var result = await _service.CreateAsync(dto);

            return Ok(new ApiResponse<MunicipalityDto>
            {
                Success = true,
                Message = "Municipality created",
                Data = result
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<MunicipalityDto>>
            {
                Success = true,
                Message = "Municipalities fetched",
                Data = result
            });
        }
    }
}

using Data.Entities;
using MFIMS_API.DTOs;
using MFIMS_API.DTOs.Invoice;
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
    public class InvoicesController : ControllerBase
    {

        private readonly InvoiceService _service;

        public InvoicesController(InvoiceService service)
        {
            _service = service;
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateInvoiceDto dto)
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.CreateAsync(dto, municipalityId);

            return Ok(new ApiResponse<InvoiceDto>
            {
                Success = true,
                Message = "Invoice created",
                Data = result
            });
        }
        [HttpGet("GetAllInvoices")]
        public async Task<IActionResult> GetAll() {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);
            var result = await _service.GetAllAysnc(municipalityId);
            return Ok(new ApiResponse<IEnumerable<InvoiceDto>> 
            { 
            Success = true,
            Message = "Invoices Fatched Succesfully",
            Data = result,
            });
        }

    }
}

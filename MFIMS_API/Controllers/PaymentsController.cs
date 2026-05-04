using Data.Entities;
using MFIMS_API.DTOs;
using MFIMS_API.DTOs.Payment;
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
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentService _service;

        public PaymentsController(PaymentService service)
        {
            _service = service;
        }

       
        [HttpPost("pay")]
        public async Task<IActionResult> Pay(CreatePaymentDto dto)
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.MakePaymentAsync(dto, municipalityId);

            return Ok(new ApiResponse<PaymentDto>
            {
                Success = true,
                Message = "Payment successful",
                Data = result
            });
        }
    }
}

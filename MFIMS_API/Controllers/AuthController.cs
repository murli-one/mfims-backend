using MFIMS_API.DTOs;
using MFIMS_API.DTOs.Auth;
using MFIMS_API.Helpers;
using MFIMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MFIMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var token = await _authService.LoginAsync(dto.UserName, dto.Password);

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Login successful",
                Data = token
            });
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Authorized",
                Data = User.Identity.Name
            });
        }


    }
}

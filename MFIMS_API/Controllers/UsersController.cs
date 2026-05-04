using MFIMS_API.DTOs.Users;
using MFIMS_API.Helpers;
using MFIMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MFIMS_API.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly UserService _service;

        public UsersController(UserService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto dto)
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.CreateAsync(dto, municipalityId);

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Message = "User created",
                Data = result
            });
        }

        [HttpGet("getAllUsers")]
        public async Task<IActionResult> GetAllUser()
        {
            var municipalityId = UserContextHelper.GetMunicipalityId(User);

            var result = await _service.GetAllUsersAsync(municipalityId);

            return Ok(new ApiResponse<IEnumerable<UserDto>>
            {
                Success = true,
                Message = "Users fetched successfully",
                Data = result
            });
        }
    }
}

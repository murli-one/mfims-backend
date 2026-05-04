using Data;
using Data.Entities;
using MFIMS_API.DTOs.Texpayer;
using MFIMS_API.DTOs.Users;
using MFIMS_API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MFIMS_API.Services
{
    public class UserService
    {
        private readonly UnitOfWork _unitOfWork;

        public UserService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto, int municipalityId)
        {
            // 1. Check duplicate
            var existing = await _unitOfWork.Users
                .FindAsync(x => x.UserName == dto.UserName);

            if (existing.Any())
                throw new BadRequestException("Username already exists");

            // 2. Check role exists
            var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);

            if (role == null)
                throw new NotFoundException("Role not found");

            // 3. Create user
            var user = new User
            {
                UserName = dto.UserName,
                PasswordHash = dto.Password, // ⚠️ plain for now
                MunicipalityId = municipalityId,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // 4. Assign role
            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = dto.RoleId
            };

            await _unitOfWork.UserRoles.AddAsync(userRole);
            await _unitOfWork.SaveChangesAsync();

            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Role = role.Name,
                email = user.Email,
            };
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync(int municipalityId) {

            var users = await _unitOfWork.Users.FindAsync(
       x => x.MunicipalityId == municipalityId && !x.IsDeleted,
       query => query
           .Include(u => u.UserRoles)
               .ThenInclude(ur => ur.Role)
   );

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                email = u.Email,

                // Take first role (assuming 1 role per user)
                Role = u.UserRoles
                            .Select(ur => ur.Role.Name)
                            .FirstOrDefault()
            });




        }






    }
}

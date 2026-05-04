using Data;
using Data.Entities;
using MFIMS_API.DTOs.Municipality;
using MFIMS_API.Exceptions;

namespace MFIMS_API.Services
{
    public class MunicipalityService
    {
        private readonly UnitOfWork _unitOfWork;

        public MunicipalityService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MunicipalityDto> CreateAsync(CreateMunicipalityDto dto)
        {
            // 1. Check duplicate
            var exists = await _unitOfWork.Municipalities
                .FindAsync(x => x.Name == dto.Name);

            if (exists.Any())
                throw new BadRequestException("Municipality already exists");

            // 2. Create municipality
            var municipality = new Municipality
            {
                Name = dto.Name,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _unitOfWork.Municipalities.AddAsync(municipality);
            await _unitOfWork.SaveChangesAsync();

            // 3. Create default Admin user
            var admin = new User
            {
                UserName = dto.Name.Replace(" ", "").ToLower() + "_admin",
                PasswordHash = "123", // practice only
                MunicipalityId = municipality.Id,
                CreatedAt = DateTime.UtcNow,
                Email = dto.Name.Replace(" ", "").ToLower() + "_admin" + "@test.com",

            };

            await _unitOfWork.Users.AddAsync(admin);
            await _unitOfWork.SaveChangesAsync();

            // 4. Assign Admin role (RoleId = 2 assumed)
            var adminRole = await _unitOfWork.Roles
                .FindAsync(r => r.Name == "Admin");

            var role = adminRole.FirstOrDefault();

            if (role == null)
                throw new Exception("Admin role not found");

            await _unitOfWork.UserRoles.AddAsync(new UserRole
            {
                UserId = admin.Id,
                RoleId = role.Id
            });

            await _unitOfWork.SaveChangesAsync();

            return new MunicipalityDto
            {
                Id = municipality.Id,
                Name = municipality.Name
            };
        }

        public async Task<IEnumerable<MunicipalityDto>> GetAllAsync()
        {
            var data = await _unitOfWork.Municipalities
                .FindAsync(x => !x.IsDeleted);

            return data.Select(m => new MunicipalityDto
            {
                Id = m.Id,
                Name = m.Name
            });
        }
    }
}

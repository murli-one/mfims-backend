using Data;
using Data.Entities;
using MFIMS_API.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MFIMS_API.Services
{
    public class AuthService
    {
        private readonly UnitOfWork unitOfWork;
        private readonly IConfiguration config;

        public AuthService(UnitOfWork unitOfWork ,IConfiguration config)
        {
            this.unitOfWork = unitOfWork;
            this.config = config;
        }

        public async Task<string> LoginAsync(string username, string password) 
        {

            var user = (await unitOfWork.Users
                        .FindAsync(
                            x => x.UserName == username,
                            include: q => q
                                .Include(u => u.UserRoles)
                                .ThenInclude(ur => ur.Role)
                        ))
                        .FirstOrDefault();

            if (user == null || user.PasswordHash != password)
                throw new UnauthorizedException("Invalid username or password");
            

            //Selecting Roles 

            var roles = user.UserRoles.Select(x => x.Role.Name).ToList();

            return GenerateJwt(user, roles);

        }

        private string GenerateJwt(User user, List<string> roles) 
        {
            var claims = new List<Claim>() {

                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("MunicipalityId", user.MunicipalityId.ToString()),

            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}

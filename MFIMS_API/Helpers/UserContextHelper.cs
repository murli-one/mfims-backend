using MFIMS_API.Exceptions;
using System.Security.Claims;

namespace MFIMS_API.Helpers
{
   
        public static class UserContextHelper
        {
            public static int GetMunicipalityId(ClaimsPrincipal user)
            {
                var claim = user.FindFirst("MunicipalityId");

                if (claim == null)
                    throw new UnauthorizedException("Municipality not found in token");

                return int.Parse(claim.Value);
            }
        }
    
}

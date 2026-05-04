using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class User : AuditableEntity
    {
        public int MunicipalityId { get; set; }

        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public Municipality Municipality { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }

    }
}

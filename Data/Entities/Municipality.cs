using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class Municipality : AuditableEntity
    {
        // Navigation
        public string Name { get; set; }
        public ICollection<User> Users { get; set; }
        public ICollection<Taxpayer> Taxpayers { get; set; }
    }
}

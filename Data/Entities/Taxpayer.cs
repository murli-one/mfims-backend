using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class Taxpayer : AuditableEntity
    {

        public int MunicipalityId { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }

        // Navigation
        public Municipality Municipality { get; set; }
        public ICollection<Invoice> Invoices { get; set; }
    }
}

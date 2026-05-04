using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class Payment : AuditableEntity
    {

        public int MunicipalityId { get; set; }
        public int InvoiceId { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }

        // Navigation
        public Municipality Municipality { get; set; }
        public Invoice Invoice { get; set; }
    }
}

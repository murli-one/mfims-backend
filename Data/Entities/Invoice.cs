using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class Invoice :AuditableEntity
    {
        public int MunicipalityId { get; set; }
        public int TaxpayerId { get; set; }

        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime InvoiceDate { get; set; }

        public bool IsPaid { get; set; }

        // Navigation
        public Municipality Municipality { get; set; }
        public Taxpayer Taxpayer { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}

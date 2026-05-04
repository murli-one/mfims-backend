namespace MFIMS_API.DTOs.Invoice
{
    public class CreateInvoiceDto
    {
        public int TaxpayerId { get; set; }
        public decimal Amount { get; set; }
    }
}

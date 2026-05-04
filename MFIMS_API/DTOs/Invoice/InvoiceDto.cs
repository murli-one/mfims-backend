namespace MFIMS_API.DTOs.Invoice
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public string TaxpayerName { get; set; }
        public bool IsPaid { get; set; }
    }
}

namespace MFIMS_API.DTOs.Payment
{
    public class CreatePaymentDto
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
    }
}

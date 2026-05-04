using Data;
using Data.Entities;
using MFIMS_API.DTOs.Payment;
using MFIMS_API.Exceptions;

namespace MFIMS_API.Services
{
    public class PaymentService
    {

        private readonly UnitOfWork _unitOfWork;

        public PaymentService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaymentDto> MakePaymentAsync(CreatePaymentDto dto, int municipalityId)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(dto.InvoiceId);

            if (invoice == null)
                throw new NotFoundException("Invoice not found");

            var payments = await _unitOfWork.Payments
                .FindAsync(p => p.InvoiceId == dto.InvoiceId);

            var totalPaid = payments.Sum(p => p.Amount);
            var remaining = invoice.Amount - totalPaid;

            if (dto.Amount > remaining)
                throw new BadRequestException("Payment exceeds remaining amount");

            var payment = new Payment
            {
                InvoiceId = dto.InvoiceId,
                MunicipalityId = municipalityId,
                Amount = dto.Amount,
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);

            if (dto.Amount == remaining)
                invoice.IsPaid = true;

            _unitOfWork.Invoices.Update(invoice);

            await _unitOfWork.SaveChangesAsync();

            return new PaymentDto
            {
                Id = payment.Id,
                InvoiceId = payment.InvoiceId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate
            };
        }
    }
}

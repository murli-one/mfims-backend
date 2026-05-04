using Data;
using Data.Entities;
using MFIMS_API.DTOs.Invoice;
using MFIMS_API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MFIMS_API.Services
{
    public class InvoiceService
    {

        private readonly UnitOfWork _unitOfWork;

        public InvoiceService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto, int municipalityId)
        {
            var taxpayer = await _unitOfWork.Taxpayers.GetByIdAsync(dto.TaxpayerId);

            if (taxpayer == null)
                throw new NotFoundException("Taxpayer not found");

            var invoice = new Invoice
            {
                TaxpayerId = dto.TaxpayerId,
                MunicipalityId = municipalityId,
                Amount = dto.Amount,
                InvoiceDate = DateTime.UtcNow,
                InvoiceNumber = GenerateInvoiceNumber(),
                IsPaid = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = invoice.Amount,
                IsPaid = invoice.IsPaid
            };
        }

        private string GenerateInvoiceNumber()
        {
            return "INV-" + DateTime.UtcNow.Ticks;
        }

        public async Task<IEnumerable<InvoiceDto>> GetAllAysnc(int municipalityId) {

            var invoices = await _unitOfWork.Invoices.FindAsync(x => x.MunicipalityId == municipalityId, 
                q=> q.Include(x=>x.Taxpayer));
            return invoices.Select(x => new InvoiceDto
            {
                Id = x.Id,
                InvoiceNumber = x.InvoiceNumber,
                Amount = x.Amount,
                IsPaid = x.IsPaid,
                TaxpayerName = x.Taxpayer.Name,
            });
        
        }


    }
}

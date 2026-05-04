using Data;
using Data.Entities;
using MFIMS_API.DTOs.Texpayer;
using MFIMS_API.Exceptions;

namespace MFIMS_API.Services
{
    public class TaxpayerService
    {

        private readonly UnitOfWork _unitOfWork;

        public TaxpayerService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TaxpayerDto>> GetAllAsync(int municipalityId)
        {
            var taxpayers = await _unitOfWork.Taxpayers
                .FindAsync(t => t.MunicipalityId == municipalityId && !t.IsDeleted);

            return taxpayers.Select(t => new TaxpayerDto
            {
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone
            });
        }

        public async Task<TaxpayerDto> CreateAsync(CreateTaxpayerDto dto, int municipalityId)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException("Name is required");

            var taxpayer = new Taxpayer
            {
                Name = dto.Name,
                Phone = dto.Phone,
                MunicipalityId = municipalityId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Taxpayers.AddAsync(taxpayer);
            await _unitOfWork.SaveChangesAsync();

            return new TaxpayerDto
            {
                Id = taxpayer.Id,
                Name = taxpayer.Name,
                Phone = taxpayer.Phone
            };
        }
    }
}

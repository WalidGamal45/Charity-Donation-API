using Application_B_Logic.Dtos;
using Application_B_Logic.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.DBContext;

namespace Application_B_Logic.Services
{
    public class DonorServices : IDonor
    {
        private readonly DonationDBContext _dbContext;

        public DonorServices(DonationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DonorDto> AddDonorAsync(DonorDto donor)
        {
            var don = new Donor
            {
             
                Name = donor.Name,
                Email = donor.Email,
            };

            _dbContext.Add(don);
            await _dbContext.SaveChangesAsync();
            return donor;

        }

        public async Task DeleteDonorAsync(int id)
        {
            var dor = await GetDonorAsyncById(id);
            if (dor == null)
                return;
            _dbContext.Remove(dor);
            await _dbContext.SaveChangesAsync();

        }

        public async Task<DonorDto> GetDonorAsyncById(int id)
        {
            var dor = await _dbContext.Donors.FirstOrDefaultAsync(d => d.Id == id);
            if (dor == null)
                return null;
            var dor2 = new DonorDto
            {
                Id = dor.Id,
                Name = dor.Name,
                Email = dor.Email
            };
            return dor2;
        }

        public async Task<IEnumerable<DonorDto>> GetDonorsAsync()
        {
            var dors = await _dbContext.Donors.Select
                (x => new DonorDto {Id = x.Id, Name = x.Name, Email = x.Email })
                .ToListAsync();

            return dors;
        }

        public async Task<DonorDto> UpdateDonorAsync(int id, DonorDto newdonor)
        {
            var olddor = await GetDonorAsyncById(id);
            if (olddor == null)
                return null;

            olddor.Name = newdonor.Name;
            olddor.Email = newdonor.Email;
            var dor = new DonorDto
            {
                Id = olddor.Id,
                Name = olddor.Name,
                Email = olddor.Email,
            };
            await _dbContext.SaveChangesAsync();
            return dor;
        }
    }
}

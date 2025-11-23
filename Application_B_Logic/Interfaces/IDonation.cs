using Application_B_Logic.Dtos;

namespace Application_B_Logic.Interfaces
{
    public interface IDonation
    {
        Task<IEnumerable<DonationDto>> GetDonationsAsync();
        Task<DonationDto> GetDonationByIdAsync(int id);
        Task<DonationDto> AddDonationAsync(DonationDto donation);
        Task<DonationDto> UpdateDonationAsync(int id, DonationDto donation);
        Task DeleteDonationAsync(int id);
    }
}

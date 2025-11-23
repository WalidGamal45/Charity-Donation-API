using Application_B_Logic.Dtos;

namespace Application_B_Logic.Interfaces
{
    public interface IDonor
    {
        Task<IEnumerable<DonorDto>> GetDonorsAsync();
        Task<DonorDto> GetDonorAsyncById(int id);
        Task<DonorDto> AddDonorAsync (DonorDto donor);
        Task<DonorDto> UpdateDonorAsync (int id, DonorDto donor);
        Task DeleteDonorAsync (int id);

    }
}

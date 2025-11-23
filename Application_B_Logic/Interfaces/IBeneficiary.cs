using Application_B_Logic.Dtos;

namespace Application_B_Logic.Interfaces
{
    public interface IBeneficiary
    {
        Task<IEnumerable<BeneficiaryDto>> GetBeneficiariesAsync();
        Task<BeneficiaryDto> GetBeneficiaryByIdAsync(int id);
        Task<BeneficiaryDto> UpdateBeneficiaryAsync(int id , BeneficiaryDto dto);
        Task DeleteBeneficiaryAsync(int id);
    }
}

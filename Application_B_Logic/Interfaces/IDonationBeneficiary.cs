using Application_B_Logic.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_B_Logic.Interfaces
{
    public  interface IDonationBeneficiary
    {
        Task<IEnumerable<DonationBeneficiaryDto>> GetDonationBeneficiariesAsync();
        Task<DonationBeneficiaryDto> GetDonationBeneficiaryByIdAsync(int donationId, int beneficiaryId);
        Task<DonationBeneficiaryDto> AddDonationBeneficiaryAsync(DonationBeneficiaryDto dto);
        Task<DonationBeneficiaryDto> UpdateDonationBeneficiaryAsync(int donationId, int beneficiaryId, DonationBeneficiaryDto dto);
        Task DeleteDonationBeneficiaryAsync(int donationId, int beneficiaryId);
    }
}

using Domain.Enums;

namespace Domain.Entities
{
    public class Beneficiary // الجهة المستفادة من التبرع 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public BeneficiaryType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<DonationBeneficiary> DonationBeneficiaries { get; set; }= new List<DonationBeneficiary>();
    }
   
}

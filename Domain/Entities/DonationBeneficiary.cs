namespace Domain.Entities
{
    public class DonationBeneficiary
    {
        public int DonationId { get; set; }
        public int BeneficiaryId { get; set; }
        public Donation Donation { get; set; }
        public Beneficiary Beneficiary { get; set; }
        public decimal AmountForThisBeneficiary { get; set; } // نسبة التبرع 

    }
}

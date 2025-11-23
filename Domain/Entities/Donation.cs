namespace Domain.Entities
{
    public class Donation // التبرع 
    {
        public int Id { get; set; }
        public int DonorId { get; set; }
        public Donor Donor { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime DonationDate { get; set; }
        public string? Notes { get; set; }
        public ICollection<DonationBeneficiary> DonationBeneficiaries { get; set; } = new List<DonationBeneficiary>();

    }
}

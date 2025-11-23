namespace Application_B_Logic.Dtos
{
    public class DonationDto
    {
        public int DonorId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime DonationDate { get; set; }
        public string? Notes { get; set; }


    }
}

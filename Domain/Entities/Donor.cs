namespace Domain.Entities
{
    public class Donor   // المتبرع 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsAnonymous { get; set; } // لو عاوز التبرع بدون اسم فى الخفى 
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();

    }
}

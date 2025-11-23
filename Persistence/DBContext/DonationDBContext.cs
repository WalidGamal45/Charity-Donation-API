using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.DBContext
{
    public class DonationDBContext : DbContext
    {
        public DonationDBContext(DbContextOptions<DonationDBContext> dbContext):base(dbContext) { }
        public DbSet<Donor> Donors { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<DonationBeneficiary> DonationBeneficiaries { get; set; }

        // to generate PK for table DonationBeneficiary
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DonationBeneficiary>()
                .HasKey(db => new { db.DonationId, db.BeneficiaryId });

            modelBuilder.Entity<DonationBeneficiary>()
                .HasOne(db => db.Donation)
                .WithMany(d => d.DonationBeneficiaries)
                .HasForeignKey(db => db.DonationId);

            modelBuilder.Entity<DonationBeneficiary>()
                .HasOne(db => db.Beneficiary)
                .WithMany(b => b.DonationBeneficiaries)
                .HasForeignKey(db => db.BeneficiaryId);
        }

    }
}

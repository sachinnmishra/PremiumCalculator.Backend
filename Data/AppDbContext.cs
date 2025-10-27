using Microsoft.EntityFrameworkCore;

namespace PremiumCalculator.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<PremiumCalculation> PremiumCalculations { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }

    public class PremiumCalculation
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string DateOfBirth { get; set; }
        public string Occupation { get; set; }
        public decimal DeathCover { get; set; }
        public decimal MonthlyPremium { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

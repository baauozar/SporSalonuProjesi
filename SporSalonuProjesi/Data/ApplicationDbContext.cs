using Microsoft.EntityFrameworkCore;
using SporSalonuProjesi.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace SporSalonuProjesi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Kendi modellerimizi DbSet olarak ekliyoruz.
        // EF Core bunları veritabanında tablolara dönüştürecek.

        public DbSet<GymClass> GymClasses { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainerAvailability> TrainerAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<PricingPlan> PricingPlans { get; set; }
        public DbSet<ContactFormMessage> ContactFormMessages { get; set; }
        public DbSet<VipRequest> VipRequests { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tablolarının düzgün çalışması için bu satır ÖNEMLİDİR!
            base.OnModelCreating(builder);

            // Gerekli özel yapılandırmaları buraya ekleyebilirsiniz.
            // Örnek: Para birimleri için hassasiyet (precision) belirleme

            builder.Entity<GymClass>()
                .Property(g => g.Fee)
                .HasPrecision(18, 2); // 18 hane, ondalıktan sonra 2 hane

            builder.Entity<PricingPlan>()
                .Property(p => p.PricePerMonth)
                .HasPrecision(18, 2);

            builder.Entity<Appointment>()
                .Property(a => a.Fee)
                .HasPrecision(18, 2);

            // Diğer özel ilişki yapılandırmaları (Fluent API) buraya eklenebilir...
        }
    }
}
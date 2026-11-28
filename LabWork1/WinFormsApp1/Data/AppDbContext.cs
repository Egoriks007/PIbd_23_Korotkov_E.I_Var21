
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using LabWork1.Entities;

namespace LabWork1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Deal> Deals { get; set; }
        public DbSet<ProvidedService> ProvidedServices { get; set; }


        // настраивает подключение к PostgreSQL
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                string connectionString = configuration.GetConnectionString("DefaultConnection");

                optionsBuilder.UseNpgsql(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Клиент - Сделки: один ко многим
            modelBuilder.Entity<Deal>()
                .HasOne(d => d.Client)
                .WithMany(c => c.Deals)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Квартира - Сделки: один ко многим
            modelBuilder.Entity<Deal>()
                .HasOne(d => d.Apartment)
                .WithMany(a => a.Deals)
                .HasForeignKey(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Сделки - Оказанные услуги:
            // одна сделка может содержать много услуг
            modelBuilder.Entity<ProvidedService>()
                .HasOne(ps => ps.Deal)
                .WithMany(d => d.ProvidedServices)
                .HasForeignKey(ps => ps.DealId)
                .OnDelete(DeleteBehavior.Cascade);

            // Услуги - Оказанные услуги:
            // одна услуга может встречаться во многих сделках
            modelBuilder.Entity<ProvidedService>()
                .HasOne(ps => ps.Service)
                .WithMany(s => s.ProvidedServices)
                .HasForeignKey(ps => ps.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Денежные значения
            modelBuilder.Entity<Apartment>()
                .Property(a => a.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Service>()
                .Property(s => s.Cost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Deal>()
                .Property(d => d.TotalAmount)
                .HasPrecision(18, 2);
        }
    }
}

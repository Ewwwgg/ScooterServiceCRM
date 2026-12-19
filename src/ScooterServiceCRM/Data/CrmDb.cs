using Microsoft.EntityFrameworkCore;
using ScooterServiceCRM.Models;

namespace ScooterServiceCRM.Data;

public sealed class CrmDb(DbContextOptions<CrmDb> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Scooter> Scooters => Set<Scooter>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Scooter>().HasIndex(x => x.Serial).IsUnique();
        model.Entity<Scooter>().HasOne(x => x.Client).WithMany(x => x.Scooters)
            .HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<ServiceRequest>().HasOne(x => x.Scooter).WithMany(x => x.Requests)
            .HasForeignKey(x => x.ScooterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<ServiceRequest>().Property(x => x.Price).HasPrecision(12, 2);
        model.Entity<ServiceRequest>().ToTable(t => t.HasCheckConstraint("CK_ServiceRequests_Price", "[Price] >= 0 AND [Price] <= 9999999.99"));
        model.Entity<Client>().HasData(
            new Client { Id = 1, Name = "Олена Бондар", Email = "olena@example.test" },
            new Client { Id = 2, Name = "Андрій Коваль", Email = "andrii@example.test" },
            new Client { Id = 3, Name = "Марія Ткачук", Email = "mariia@example.test" });
        model.Entity<Scooter>().HasData(
            new Scooter { Id = 1, ClientId = 1, Model = "Segway Ninebot Max G30", Serial = "SC-1048", Status = ScooterStatus.InRepair },
            new Scooter { Id = 2, ClientId = 2, Model = "Xiaomi Mi Scooter 4", Serial = "SC-2051", Status = ScooterStatus.Available },
            new Scooter { Id = 3, ClientId = 3, Model = "Kugoo Kirin G2 Pro", Serial = "SC-3062", Status = ScooterStatus.InRepair },
            new Scooter { Id = 4, ClientId = 1, Model = "NIU KQi3 Sport", Serial = "SC-4084", Status = ScooterStatus.Returned });
        model.Entity<ServiceRequest>().HasData(
            new ServiceRequest { Id = 1, ScooterId = 1, Description = "Заміна гальмівних колодок", Price = 2450m, Status = RequestStatus.InProgress },
            new ServiceRequest { Id = 2, ScooterId = 2, Description = "Діагностика акумулятора", Price = 1250m, Status = RequestStatus.New },
            new ServiceRequest { Id = 3, ScooterId = 4, Description = "Заміна покришки", Price = 4950m, Status = RequestStatus.Completed });
    }
}

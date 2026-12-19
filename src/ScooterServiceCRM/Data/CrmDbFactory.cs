using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ScooterServiceCRM.Data;

public sealed class CrmDbFactory : IDesignTimeDbContextFactory<CrmDb>
{
    public CrmDb CreateDbContext(string[] args)
    {
        // Offline migration generation needs provider metadata, not a live connection.
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Scooter")
            ?? "Server=localhost;Database=ScooterServiceCRM;Integrated Security=true;Encrypt=true;";
        return new CrmDb(new DbContextOptionsBuilder<CrmDb>().UseSqlServer(connection).Options);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Milshop.Infrastructure.Data;

public class MilshopDbContextFactory : IDesignTimeDbContextFactory<MilshopDbContext>
{
    public MilshopDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"))
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<MilshopDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        return new MilshopDbContext(optionsBuilder.Options);
    }
}

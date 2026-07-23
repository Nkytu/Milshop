using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Milshop.API.Entities;

namespace Milshop.API.Data;

public class MilshopDbContext : IdentityDbContext<Usuario>
{
    public MilshopDbContext(DbContextOptions<MilshopDbContext> options)
        : base(options)
    {
    }
}
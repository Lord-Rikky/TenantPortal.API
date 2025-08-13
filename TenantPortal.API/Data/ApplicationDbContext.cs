using Microsoft.EntityFrameworkCore;

namespace TenantPortal.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Tenant> tenants { get; set; }
        public DbSet<Landlord> Landlords { get; set; }
    }
}

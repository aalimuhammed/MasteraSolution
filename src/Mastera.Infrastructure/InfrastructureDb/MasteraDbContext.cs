using Microsoft.EntityFrameworkCore;
using Mastera.Domain.Entities;

namespace Mastera.Infrastructure.InfrastructureDb
{
    public class MasteraDbContext : DbContext
    {
        public MasteraDbContext(DbContextOptions<MasteraDbContext> options) : base(options)
        {
        }

        public DbSet<BusinessPartner> BusinessPartners { get; set; } = null!;
        public DbSet<BusinessPartnerIdentification> BusinessPartnerIdentifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<BusinessPartner>().HasIndex(b => new { b.PartnerNumber, b.CompanyCode });
            //modelBuilder.Entity<BusinessPartnerItem>().HasIndex(i => new { i.PartnerNumber, i.CompanyCode });
            modelBuilder.Entity<BusinessPartnerIdentification>().HasIndex(i => new { i.PartnerNumber, i.CompanyCode });

            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(MasteraDbContext).Assembly);
            //base.OnModelCreating(modelBuilder);
        }
    }
}

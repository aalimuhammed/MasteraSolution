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
        public DbSet<BusinessPartnerCompany> BusinessPartnerCompanies { get; set; } = null!;
        public DbSet<BusinessPartnerIndustry> BusinessPartnerIndustries { get; set; } = null!;
        public DbSet<SysUsers> SysUsers { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BusinessPartner>()
                .HasIndex(b => new { b.PartnerNumber })
                .IsUnique();

            modelBuilder.Entity<BusinessPartnerIdentification>()
                .HasIndex(i => new { i.PartnerNumber });

            modelBuilder.Entity<BusinessPartnerCompany>()
               .HasIndex(i => new { i.PartnerNumber , i.CompanyCode });

            modelBuilder.Entity<BusinessPartnerIndustry>()
               .HasIndex(i => new { i.PartnerNumber , i.IndustryCode});

            modelBuilder.Entity<SysUsers>()
                .Property(e => e.Email)
                .IsRequired(true)
                .HasMaxLength(50);

            modelBuilder.Entity<SysUsers>()
                .Property(e => e.FullName)
                .IsRequired(true)
                .HasMaxLength(50);

            modelBuilder.Entity<SysUsers>()
               .Property(e => e.Password)
               .IsRequired(true)
               .HasMaxLength(255);

            modelBuilder.Entity<SysUsers>()
               .Property(e => e.CompanyCode)
               .IsRequired(true)
               .HasMaxLength(20);

            modelBuilder.Entity<SysUsers>()
               .Property(e => e.Roles)
               .HasConversion<int>()
               .IsRequired(true)
               .HasMaxLength(20);

            modelBuilder.Entity<SysUsers>()
               .HasIndex(i => new { i.Email });

            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(MasteraDbContext).Assembly);
            //base.OnModelCreating(modelBuilder);
        }
    }
}

using Mastera.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mastera.Infrastructure.Configuration
{
    internal class BusinessPartnerConfiguration : IEntityTypeConfiguration<BusinessPartner>
    {
        public void Configure(EntityTypeBuilder<BusinessPartner> builder)
        {
            builder.HasIndex(b => new { b.PartnerNumber })
               .IsUnique();

            builder.HasIndex(builder => builder.SearchTerm1)
                    .IsUnique();
        }
    }
}

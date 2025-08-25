using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Persistence.Configuration
{
    public class TablaMaestraConfig : IEntityTypeConfiguration<TablaMaestra>
    {
        public void Configure(EntityTypeBuilder<TablaMaestra> builder)
        {
            builder.Property(t => t.Id)
           .ValueGeneratedNever();
        }
    }
}

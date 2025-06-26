using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerZipCodeConfiguration : IEntityTypeConfiguration<ConsumerZipCode>
    {
        public void Configure(EntityTypeBuilder<ConsumerZipCode> builder)
        {
            builder.ToTable("ConsumerZipCodes");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ZipCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.CreatedBy)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            builder.Property(e => e.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(e => e.UpdatedAt);

            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}

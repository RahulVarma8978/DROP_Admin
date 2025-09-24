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
    public class CountryListConfiguration : IEntityTypeConfiguration<CountryList>
    {
        public void Configure(EntityTypeBuilder<CountryList> builder)
        {
            builder.ToTable("CountryLists");

            builder.HasKey(e => e.id);

            builder.Property(e => e.name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.phonecode)
               .IsRequired();


            //builder.Property(e => e.CreatedBy)
            //    .HasMaxLength(200)
            //    .IsRequired();

            //builder.Property(e => e.CreatedAt)
            //    .IsRequired();

            //builder.Property(e => e.UpdatedBy)
            //    .HasMaxLength(200);

            //builder.Property(e => e.UpdatedAt);

            //builder.Property(e => e.RowVersion)
            //    .IsRowVersion()
            //    .IsConcurrencyToken();
        }
    }
}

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
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ZipCode).IsRequired().HasMaxLength(10);
        }
    }
}

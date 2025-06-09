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
    public class ConsumerPhoneConfiguration : IEntityTypeConfiguration<ConsumerPhone>
    {
        public void Configure(EntityTypeBuilder<ConsumerPhone> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
        }
    }
}

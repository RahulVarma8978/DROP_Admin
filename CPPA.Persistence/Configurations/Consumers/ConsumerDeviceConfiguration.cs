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
    public class ConsumerDeviceConfiguration : IEntityTypeConfiguration<ConsumerDevice>
    {
        public void Configure(EntityTypeBuilder<ConsumerDevice> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DeviceIdentifier).IsRequired().HasMaxLength(100);
        }
    }
}

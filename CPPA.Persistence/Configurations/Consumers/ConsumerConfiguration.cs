using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerConfiguration : IEntityTypeConfiguration<Consumer>
    {
        public void Configure(EntityTypeBuilder<Consumer> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DateOfBirth).IsRequired();
            builder.Property(x => x.IsAuthorizedAgent).IsRequired();

            builder.HasMany(x => x.Names).WithOne(x => x.Consumer).HasForeignKey(x => x.ConsumerId);
            builder.HasMany(x => x.Emails).WithOne(x => x.Consumer).HasForeignKey(x => x.ConsumerId);
            builder.HasMany(x => x.Phones).WithOne(x => x.Consumer).HasForeignKey(x => x.ConsumerId);
            builder.HasMany(x => x.Devices).WithOne(x => x.Consumer).HasForeignKey(x => x.ConsumerId);
            builder.HasMany(x => x.ZipCodes).WithOne(x => x.Consumer).HasForeignKey(x => x.ConsumerId);
        }
    }
}

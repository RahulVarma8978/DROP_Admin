using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerConfiguration : IEntityTypeConfiguration<Consumer>
    {
        public void Configure(EntityTypeBuilder<Consumer> builder)
        {
            builder.ToTable("Consumers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.DateOfBirth)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.IsAuthorizedAgent)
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

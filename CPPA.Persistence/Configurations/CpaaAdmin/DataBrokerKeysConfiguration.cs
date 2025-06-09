using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataBrokerKeysConfiguration : IEntityTypeConfiguration<DataBrokerKey>
    {
        public void Configure(EntityTypeBuilder<DataBrokerKey> builder)
        {
            builder.ToTable("DataBrokerKey", "dbo");

            // Primary key
            builder.HasKey(x => x.Id);

            // Property configurations
            builder.Property(x => x.BrokerKey)
                .HasMaxLength(100); // Optional property

            builder.Property(x => x.StartDate)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(x => x.EndDate)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(x => x.StatusCodeId)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(x => x.UpdatedAt)
                .HasColumnType("datetime");

            builder.Property(x => x.RowVersion)
                .IsRequired()
                .HasColumnType("rowversion");

            // Relationships
            builder.HasOne(x => x.DataBroker)
                .WithMany(x => x.DataBrokerKeys)
                .HasForeignKey(x => x.DataBrokerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.StatusCode)
                .WithMany(x => x.DataBrokerKeys)
                .HasForeignKey(x => x.StatusCodeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
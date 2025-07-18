using CPPA.Domain.Entities.Consumers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerNamesDeletionStatusConfiguration : IEntityTypeConfiguration<ConsumerNamesDeletionStatus>
    {
        public void Configure(EntityTypeBuilder<ConsumerNamesDeletionStatus> builder)
        {
            builder.ToTable("ConsumerNamesDeletionStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ConsumerName)
                .HasMaxLength(300)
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

            builder.HasOne(e => e.DataBroker)
                .WithMany() // Or .WithMany(b => b.ConsumerNamesDeletionStatuses)
                .HasForeignKey(e => e.DataBrokerId)
                .HasConstraintName("FK_ConsumerNamesDeletionStatus_DataBrokers")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DeletionStatus)
                .WithMany() // Or .WithMany(d => d.ConsumerNamesDeletionStatuses)
                .HasForeignKey(e => e.DeletionStatusId)
                .HasConstraintName("FK_ConsumerNamesDeletionStatus_DeletionStatus")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DropRequest)
                .WithMany() // Or .WithMany(r => r.ConsumerNamesDeletionStatuses)
                .HasForeignKey(e => e.RequestId)
                .HasConstraintName("FK_ConsumerNamesDeletionStatus_DropRequests")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(e => e.HashTypeId)
                .IsRequired();

            builder.HasOne(e => e.LookUpCode)
                .WithMany()  // or .WithMany(l => l.ConsumerNamesDeletionStatuses) if configured
                .HasForeignKey(e => e.HashTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ConsumerNamesDeletionStatus_LookUpCode");
        }
    }
}

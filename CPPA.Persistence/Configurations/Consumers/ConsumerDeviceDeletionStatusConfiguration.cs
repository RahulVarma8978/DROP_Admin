using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerDeviceDeletionStatusConfiguration : IEntityTypeConfiguration<ConsumerDeviceDeletionStatus>
    {
        public void Configure(EntityTypeBuilder<ConsumerDeviceDeletionStatus> builder)
        {
            builder.ToTable("ConsumerDeviceDeletionStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.DeviceInfo)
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
                .WithMany() // Add collection in DataBroker if needed
                .HasForeignKey(e => e.DataBrokerId)
                .HasConstraintName("FK_ConsumerDeviceDeletionStatus_DataBrokers")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DeletionStatus)
                .WithMany() // Add collection in DeletionStatus if needed
                .HasForeignKey(e => e.DeletionStatusId)
                .HasConstraintName("FK_ConsumerDeviceDeletionStatus_DeletionStatus")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DropRequest)
                .WithMany() // Add collection in DropRequest if needed
                .HasForeignKey(e => e.RequestId)
                .HasConstraintName("FK_ConsumerDeviceDeletionStatus_DropRequests");
        }
    }
}

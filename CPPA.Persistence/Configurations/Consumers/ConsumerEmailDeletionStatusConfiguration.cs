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
    public class ConsumerEmailDeletionStatusConfiguration : IEntityTypeConfiguration<ConsumerEmailDeletionStatus>
    {
        public void Configure(EntityTypeBuilder<ConsumerEmailDeletionStatus> builder)
        {
            builder.ToTable("ConsumerEmailDeletionStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ConsumerEmail)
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
                .WithMany() // Or add collection in DataBroker
                .HasForeignKey(e => e.DataBrokerId)
                .HasConstraintName("FK_ConsumerEmailDeletionStatus_DataBrokers")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DeletionStatus)
                .WithMany() // Or add collection in DeletionStatus
                .HasForeignKey(e => e.DeletionStatusId)
                .HasConstraintName("FK_ConsumerEmailDeletionStatus_DeletionStatus")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DropRequest)
                .WithMany() // Or add collection in DropRequest
                .HasForeignKey(e => e.RequestId)
                .HasConstraintName("FK_ConsumerEmailDeletionStatus_DropRequests")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

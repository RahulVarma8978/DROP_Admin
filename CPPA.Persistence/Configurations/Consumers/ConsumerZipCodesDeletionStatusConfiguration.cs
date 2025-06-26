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
    public class ConsumerZipCodesDeletionStatusConfiguration : IEntityTypeConfiguration<ConsumerZipCodesDeletionStatus>
    {
        public void Configure(EntityTypeBuilder<ConsumerZipCodesDeletionStatus> builder)
        {
            builder.ToTable("ConsumerZipCodesDeletionStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.ConsumerZipCode)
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
                .WithMany() // optionally add collection navigation
                .HasForeignKey(e => e.DataBrokerId)
                .HasConstraintName("FK_ConsumerZipCodesDeletionStatus_DataBrokers")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DeletionStatus)
                .WithMany()
                .HasForeignKey(e => e.DeletionStatusId)
                .HasConstraintName("FK_ConsumerZipCodesDeletionStatus_DeletionStatus")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DropRequest)
                .WithMany()
                .HasForeignKey(e => e.RequestId)
                .HasConstraintName("FK_ConsumerZipCodesDeletionStatus_DropRequests")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

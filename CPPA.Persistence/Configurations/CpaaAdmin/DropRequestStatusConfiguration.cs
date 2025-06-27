using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DropRequestStatusConfiguration : IEntityTypeConfiguration<DropRequestStatus>
    {
        public void Configure(EntityTypeBuilder<DropRequestStatus> builder)
        {
            builder.ToTable("DropRequestStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.DatabrokerComments)
                .HasColumnType("nvarchar(max)");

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

            //builder.HasOne(e => e.DataBroker)
            //    .WithMany() // optionally add collection navigation property
            //    .HasForeignKey(e => e.DataBrokerId)
            //    .HasConstraintName("FK_DropRequestStatus_DataBrokers")
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.DropRequest)
                .WithMany(e => e.DropRequestStatuses) // optionally add collection navigation property
                .HasForeignKey(e => e.DropRequestId)
                .HasConstraintName("FK_DropRequestStatus_DropRequests")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Status)
                .WithMany() // optionally add collection navigation property
                .HasForeignKey(e => e.DropRequestStatusId)
                .HasConstraintName("FK_DropRequestStatus_Status")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

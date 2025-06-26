using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using CPPA.Domain.Entities.Consumer;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class StatusTypeConfiguration : IEntityTypeConfiguration<StatusType>
    {
        public void Configure(EntityTypeBuilder<StatusType> builder)
        {
            builder.ToTable("StatusType");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.StatusTypeName)
                .HasColumnName("StatusType")
                .HasMaxLength(100)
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

    public class StatusConfiguration : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> builder)
        {
            builder.ToTable("Status");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.StatusDescription)
                .HasMaxLength(100)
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

            builder.HasOne(e => e.StatusType)
                .WithMany(t => t.Statuses)
                .HasForeignKey(e => e.StatusTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class DeletionStatusConfiguration : IEntityTypeConfiguration<DeletionStatus>
    {
        public void Configure(EntityTypeBuilder<DeletionStatus> builder)
        {
            builder.ToTable("DeletionStatus");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.StatusDescription)
                .HasMaxLength(100)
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

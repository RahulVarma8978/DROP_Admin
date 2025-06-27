using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DropRequestConfiguration : IEntityTypeConfiguration<DropRequest>
    {
        public void Configure(EntityTypeBuilder<DropRequest> builder)
        {
            builder.ToTable("DropRequests", "dbo");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedBy)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime");

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(x => x.UpdatedAt)
                .HasColumnType("datetime");

            builder.Property(x => x.SubmittedByAgent);

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(e => e.Status)
               .WithMany() // optionally add collection navigation in Status
               .HasForeignKey(e => e.DropRequestStatusId)
               .HasConstraintName("FK_DropRequests_Status")
               .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(x => x.StatusCode)
            //    .WithMany(x => x.DropRequests)
            //    .HasForeignKey(x => x.DropRequestStatusId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(x => x.DropRequestExcludedDataBrokers)
            //    .WithOne(x => x.DropRequest)
            //    .HasForeignKey(x => x.DropRequestId)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
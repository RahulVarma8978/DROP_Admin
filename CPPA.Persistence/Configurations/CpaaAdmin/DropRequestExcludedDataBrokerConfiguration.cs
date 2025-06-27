using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DropRequestExcludedDataBrokerConfiguration : IEntityTypeConfiguration<DropRequestExcludedDataBroker>
    {
        public void Configure(EntityTypeBuilder<DropRequestExcludedDataBroker> builder)
        {
            builder.ToTable("DropRequestExcludedDataBrokers", "dbo");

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

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            //builder.HasOne(x => x.DataBroker)
            //    .WithMany(x => x.DropRequestExcludedDataBrokers)
            //    .HasForeignKey(x => x.DataBrokerId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(x => x.DropRequest)
            //    .WithMany(x => x.DropRequestExcludedDataBrokers)
            //    .HasForeignKey(x => x.DropRequestId)
            //    .IsRequired()
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
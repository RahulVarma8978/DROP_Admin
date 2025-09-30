using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataUploadConfiguration : IEntityTypeConfiguration<DataUpload>
    {
        public void Configure(EntityTypeBuilder<DataUpload> b)
        {
            b.ToTable("DataUpload", "dbo");
            b.HasKey(x => x.Id);

            b.Property(x => x.DataBrokerId).IsRequired();
            b.Property(x => x.RunId).HasMaxLength(50).IsRequired();
            b.Property(x => x.FileName).HasMaxLength(300).IsRequired();

            b.Property(x => x.TotalRecordCount).IsRequired();
            b.Property(x => x.UpdatedRecordCount).IsRequired();
            b.Property(x => x.RejectedRecordCount).IsRequired();

            b.Property(x => x.UploadedAt)
            .IsRequired()
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

            b.Property(x => x.ProcessedAt)
             .HasColumnType("datetime2(3)");

            b.Property(x => x.Status).IsRequired();

            b.Property(x => x.RowVersion)
             .IsRowVersion()
             .IsConcurrencyToken();
        }
    }
}
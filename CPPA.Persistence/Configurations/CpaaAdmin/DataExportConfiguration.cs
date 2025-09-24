using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    internal class DataExportConfiguration : IEntityTypeConfiguration<DataExport>
    {
        public void Configure(EntityTypeBuilder<DataExport> builder)
        {
            builder.ToTable("DataExport", "dbo");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.DataBrokerId).IsRequired();
            builder.Property(x => x.RunId).HasMaxLength(50).IsRequired();

            builder.Property(x => x.ExportedRecordCount).IsRequired();
            builder.Property(x => x.ExportedAt).HasColumnType("datetime2(3)").IsRequired();
            builder.Property(x => x.DownloadedAt).HasColumnType("datetime2(3)");
            builder.Property(x => x.RowVersion)
             .IsRowVersion()
             .IsConcurrencyToken();
        }
    }
}
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataAmendConfiguration : IEntityTypeConfiguration<DataAmend>
    {
        public void Configure(EntityTypeBuilder<DataAmend> b)
        {
            b.ToTable("DataAmend", "dbo");
            b.HasKey(x => x.Id);

            b.Property(x => x.DataBrokerId).IsRequired();
            b.Property(x => x.RunId).HasMaxLength(50).IsRequired();
            b.Property(x => x.FileName).HasMaxLength(300).IsRequired();

            b.Property(x => x.TotalRecordCount).IsRequired();
            b.Property(x => x.AmendedRecordCount).IsRequired();
            b.Property(x => x.RejectedRecordCount).IsRequired();

            b.Property(x => x.AmendedAt)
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

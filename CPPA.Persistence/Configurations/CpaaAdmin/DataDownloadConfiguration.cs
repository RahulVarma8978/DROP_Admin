using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataDownloadConfiguration : IEntityTypeConfiguration<DataDownload>
    {
        public void Configure(EntityTypeBuilder<DataDownload> builder)
        {
            builder.ToTable("DataDownload", "dbo");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedBy)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(x => x.UpdatedBy)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.UpdatedAt)
                .HasColumnType("datetime");

            builder.Property(x => x.DownloadAt)
                .HasColumnType("datetime");

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(x => x.DataBrokerKey)
                .WithMany() // or .WithMany(b => b.DataDownloads)
                .HasForeignKey(x => x.DataBrokerKeyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DataDownload_DataBrokerKey");

            builder.HasOne(x => x.Status)
                .WithMany() // or .WithMany(s => s.DataDownloads)
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_DataDownload_Status");
        }
    }
}

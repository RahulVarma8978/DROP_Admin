using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class LookUpCodeConfiguration : IEntityTypeConfiguration<LookUpCode>
    {
        public void Configure(EntityTypeBuilder<LookUpCode> builder)
        {
            builder.ToTable("LookUpCode", "dbo");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.CodeName)
                .IsUnique();

            builder.Property(x => x.CodeName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(255)
                .IsUnicode(false);

            builder.Property(x => x.Order)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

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

            builder.HasOne(x => x.StatusType)
                .WithMany(x => x.LookUpCodes)
                .HasForeignKey(x => x.StatusTypeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

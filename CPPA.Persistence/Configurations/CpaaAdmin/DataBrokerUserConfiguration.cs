using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataBrokerUserConfiguration : IEntityTypeConfiguration<DataBrokerUser>
    {
        public void Configure(EntityTypeBuilder<DataBrokerUser> builder)
        {
            builder.ToTable("DataBrokerUsers", "dbo");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrganizationEinTin)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.LoginEmail)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(x => x.Databroker)
                .WithMany(x => x.DataBrokerUsers)
                .HasForeignKey(x => x.DatabrokerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataBrokerConfiguration : IEntityTypeConfiguration<DataBroker>
    {
        public void Configure(EntityTypeBuilder<DataBroker> builder)
        {
            builder.ToTable("DataBrokers", "dbo");

            // Key configuration
            builder.HasKey(x => x.Id);

            // Property configurations
            builder.Property(x => x.OrganizationName)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.BusinessName)
                .HasMaxLength(500);

            builder.Property(x => x.PrimaryWebSite)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(x => x.Address)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.PrimaryEmailAddress)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.PrimaryPhoneNumber)
                .HasMaxLength(50);

            builder.Property(x => x.PrimaryAddressComments)
                .IsRequired();

            builder.Property(x => x.PointOfContactLastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PointOfContactFirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PointOfContactMiddleName)
                .HasMaxLength(100);

            builder.Property(x => x.PointOfContactEmailAddress)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PointOfContactPhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.CreatedBy)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(x => x.UpdatedAt)
                .HasColumnType("datetime");

            builder.Property(x => x.RowVersion)
            .IsRequired()
            .HasColumnType("rowversion")
            .ValueGeneratedOnAddOrUpdate();

            builder.Property(x => x.AdditionalInformations);
            builder.Property(x => x.FNName);
            builder.Property(x => x.SignDate).HasColumnType("datetime");
            builder.Property(x => x.JobTitle);
            builder.Property(x => x.PaymentMethod).HasDefaultValue(false);

            // Relationships
            builder.HasOne(x => x.FinancialYear)
                .WithMany(x => x.DataBrokers)
                .HasForeignKey(x => x.FinancialYearId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StatusCode)
                .WithMany(x => x.DataBrokers)
                .HasForeignKey(x => x.StatusCodeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-many relationships
            builder.HasMany(x => x.DataBrokerKeys)
                .WithOne(x => x.DataBroker)
                .HasForeignKey(x => x.DataBrokerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DataBrokerKeyPreferences)
            .WithOne(x => x.DataBroker)
            .HasForeignKey(x => x.DataBrokerId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DataBrokerQuestionAnswers)
                .WithOne(x => x.DataBroker)
                .HasForeignKey(x => x.DataBrokerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DataBrokerUsers)
                .WithOne(x => x.Databroker)
                .HasForeignKey(x => x.DatabrokerId)
                .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(x => x.DropRequestExcludedDataBrokers)
            //    .WithOne(x => x.DataBroker)
            //    .HasForeignKey(x => x.DataBrokerId)
            //    .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DatabrokerPayments)
                .WithOne(x => x.Databroker)
                .HasForeignKey(x => x.DatabrokerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
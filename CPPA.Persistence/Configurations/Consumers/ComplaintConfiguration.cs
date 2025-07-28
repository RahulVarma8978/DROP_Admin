using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
    {
        public void Configure(EntityTypeBuilder<Complaint> builder)
        {
            builder.ToTable("Complaints");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.ContactFirstName)
                .HasMaxLength(100);

            builder.Property(c => c.ContactLastName)
                .HasMaxLength(100);

            builder.Property(c => c.ContactMiddleName)
                .HasMaxLength(100);

            builder.Property(c => c.ContactSuffix)
                .HasMaxLength(20);

            builder.Property(c => c.ContactPhoneNumber)
                .HasMaxLength(100);

            builder.Property(c => c.ContactEmail)
                .HasMaxLength(200);

            builder.Property(c => c.ZendeskTicketID)
                .HasMaxLength(500);

            builder.Property(c => c.Category)
                .HasMaxLength(50);

            builder.Property(c => c.AdditionalInformation);

            builder.Property(c => c.CreatedBy)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(c => c.UpdatedAt);

            builder.Property(c => c.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(c => c.ContactReasonLookup)
                .WithMany()
                .HasForeignKey(c => c.ContactReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Status)
                .WithMany()
                .HasForeignKey(c => c.StatusId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

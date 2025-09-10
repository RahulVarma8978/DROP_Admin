using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerConfiguration : IEntityTypeConfiguration<Consumer>
    {
        public void Configure(EntityTypeBuilder<Consumer> builder)
        {
            builder.ToTable("Consumers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.DateOfBirth)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.IsAuthorizedAgent)
                .IsRequired();

            builder.Property(e => e.CreatedBy)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            builder.Property(e => e.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(e => e.UpdatedAt);

            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(c => c.ConsumerStatus)
               .WithMany()
               .HasForeignKey(c => c.ConsumerStatusId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Emails)
                .WithOne(e => e.Consumer)
                .HasForeignKey(e => e.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(c => c.Names)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.ZipCodes)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Devices)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Phones)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.DropRequests)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.MAIDs)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.VINs)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(c => c.TVIDs)
                .WithOne(n => n.Consumer)
                .HasForeignKey(n => n.ConsumerGuid)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Agents)
            .WithOne(a => a.Consumer)
            .HasForeignKey<ConsumerAgent>(a => a.ConsumerGuid)
            .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
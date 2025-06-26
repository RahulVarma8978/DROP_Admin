using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Consumer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class ConsumerAgentConfiguration : IEntityTypeConfiguration<ConsumerAgent>
    {
        public void Configure(EntityTypeBuilder<ConsumerAgent> builder)
        {
            builder.ToTable("ConsumerAgent");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.FirstName)
                .HasMaxLength(100);

            builder.Property(e => e.LastName)
                .HasMaxLength(100);

            builder.Property(e => e.Address)
                .HasMaxLength(500);

            builder.Property(e => e.PhoneNumber)
                .HasMaxLength(50);

            builder.Property(e => e.EmailAddress)
                .HasMaxLength(200);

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

            builder.HasOne(e => e.Consumer)
                .WithMany() // or `.WithMany(c => c.ConsumerAgents)` if there's a collection in Consumer
                .HasForeignKey(e => e.ConsumerGuid)
                .HasConstraintName("FK_ConsumerAgent_Consumers")
                .OnDelete(DeleteBehavior.Restrict); // Change if cascade is required
        }
    }
}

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

            // Primary Key
            builder.HasKey(e => e.Id);

            // Properties
            //builder.Property(e => e.Id)
            //       .IsRequired();

            builder.Property(e => e.ConsumerGuid)
                   .IsRequired();

            builder.Property(e => e.RelationshipToIndividualId)
                   .IsRequired();

            builder.Property(e => e.BusinessName)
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

            // Relationships
            //    builder.HasOne(e => e.Consumer)
            //           .WithMany() 
            //           .HasForeignKey(e => e.ConsumerGuid)
            //           .HasConstraintName("FK_ConsumerAgent_Consumer")
            //           .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.RelationshipToIndividual)
                   .WithMany()
                   .HasForeignKey(e => e.RelationshipToIndividualId)
                   .HasConstraintName("FK_ConsumerAgent_ConsumerAgentCode")
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

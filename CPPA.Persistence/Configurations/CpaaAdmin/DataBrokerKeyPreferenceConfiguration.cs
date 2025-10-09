using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DataBrokerKeyPreferenceConfiguration : IEntityTypeConfiguration<DataBrokerKeyPreference>
    {
        public void Configure(EntityTypeBuilder<DataBrokerKeyPreference> builder)
        {
            builder.ToTable("DataBrokerKeyPreferences", "dbo");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .IsRequired();

            builder.Property(e => e.DataBrokerId)
                .IsRequired();

            builder.Property(e => e.DataBrokerKeyId);

            builder.Property(e => e.DataPreferenceCodeId)
                .IsRequired();

            builder.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            builder.Property(e => e.UpdatedBy)
                .HasMaxLength(200);

            builder.Property(e => e.UpdatedAt);

            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(e => e.DataBrokerKey)
                .WithMany(k => k.DataBrokerKeyPreferences)
                .HasForeignKey(e => e.DataBrokerKeyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.DataBroker)
                .WithMany(k => k.DataBrokerKeyPreferences)
                .HasForeignKey(e => e.DataBrokerKeyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

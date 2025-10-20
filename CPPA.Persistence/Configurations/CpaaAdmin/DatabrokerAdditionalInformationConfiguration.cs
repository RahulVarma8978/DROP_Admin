using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Configurations.CpaaAdmin
{
    public class DatabrokerAdditionalInformationConfiguration : IEntityTypeConfiguration<DatabrokerAdditionalInformation>
    {
        public void Configure(EntityTypeBuilder<DatabrokerAdditionalInformation> entity)
        {
            entity.ToTable("DataBrokersAdditionalInformation");

            // Primary key
            entity.HasKey(e => e.Id);

            // Properties
            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.DatabrokerId)
                .IsRequired();

            entity.Property(e => e.FinancialYearId)
                .IsRequired();

            entity.Property(x => x.AdditionalInformation)
              .HasMaxLength(500);

            entity.Property(x => x.PaymentMethod)
              .HasMaxLength(3);

            entity.Property(x => x.Name)
             .HasMaxLength(50);

            entity.Property(x => x.JobTitle)
             .HasMaxLength(30);

            entity.Property(e => e.DateSign)
                .HasColumnType("datetime2")
                .IsRequired();

            entity.Property(e => e.CreatedBy)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.UpdatedBy);

            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(x => x.FinancialYear)
                .WithMany(x => x.DatabrokerAdditionalInformations)
                .HasForeignKey(x => x.FinancialYearId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Databroker)
               .WithMany(x => x.DatabrokerAdditionalInformations)
               .HasForeignKey(x => x.DatabrokerId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

            foreach (var property in entity.Metadata.GetProperties())
            {
                if (property.IsShadowProperty())
                {
                    Console.WriteLine($"[SHADOW] {entity.Metadata.ClrType.Name}.{property.Name}");
                }
            }
        }
    }
}

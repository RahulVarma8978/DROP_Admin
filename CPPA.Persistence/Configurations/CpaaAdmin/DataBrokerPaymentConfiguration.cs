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
    public class DataBrokerPaymentConfiguration : IEntityTypeConfiguration<DatabrokerPayment>
    {
        public void Configure(EntityTypeBuilder<DatabrokerPayment> entity)
        {
            entity.ToTable("DatabrokerPayments");

            // Primary key
            entity.HasKey(e => e.Id);

            // Properties
            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.DatabrokerId)
                .IsRequired();

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .IsRequired();

            entity.Property(e => e.PaymentStatusId)
                .IsRequired();

            entity.Property(e => e.FinancialYearId)
                .IsRequired();

            entity.Property(e => e.PaymentTypeId)
                .IsRequired();

            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.Property(e => e.ReceiptNumber)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedBy)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.UpdatedBy);

            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime2");

            entity.HasOne(x => x.PaymentStatus)
                .WithMany()
                .HasForeignKey(x => x.PaymentStatusId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.FinancialYear)
                .WithMany(x => x.DatabrokerPayments)
                .HasForeignKey(x => x.FinancialYearId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.PaymentType)
                .WithMany()
                .HasForeignKey(x => x.PaymentTypeId)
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

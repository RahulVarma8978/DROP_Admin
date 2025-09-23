using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Persistence.Configurations.Consumers
{
    public class BrokerWorkItemConfiguration
    {
        public void Configure(EntityTypeBuilder<BrokerWorkItem> b)
        {
            b.ToTable("BrokerWorkItem", "dbo");

            b.HasKey(x => x.WorkItemId);
            b.Property(x => x.WorkItemId).ValueGeneratedOnAdd();

            b.Property(x => x.ComboKind).HasColumnType("tinyint");
            b.Property(x => x.Status).HasColumnType("tinyint");
            b.Property(x => x.CreatedAtUtc).HasColumnType("datetime2(3)");
            b.Property(x => x.ExportedAtUtc).HasColumnType("datetime2(3)");
            b.Property(x => x.RespondedAtUtc).HasColumnType("datetime2(3)");

            b.HasIndex(x => new { x.BrokerId, x.ComboKind, x.ComboId })
             .IsUnique()
             .HasDatabaseName("UX_BrokerWork");

            b.HasOne(x => x.DataBroker)
             .WithMany()
             .HasForeignKey(x => x.BrokerId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.DropRequest)
             .WithMany()
             .HasForeignKey(x => x.RequestId)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Contexts.SeedData
{
    public static class FinancialYearSeedData
    {
        public static void Seed(EntityTypeBuilder<FinancialYear> builder)
        {
            builder.HasData(
               new FinancialYear
               {
                   Id = Guid.Parse("8d3b8e3f-91d7-4c92-b764-58d307c74f17"),
                   Year = 2024,
                   StartDate = new DateTime(2024, 01, 01),
                   EndDate = new DateTime(2024, 12, 31),
                   DueDate = new DateTime(2025, 03, 31),
                   Amount = 1000000.00m,
                   CreatedBy = "System",
                   CreatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
                   UpdatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
                   UpdatedBy = "System"

               },
        new FinancialYear
        {
            Id = Guid.Parse("aa1d3c92-bb8e-4bc7-b8de-f5414e2a2b35"),
            Year = 2025,
            StartDate = new DateTime(2025, 01, 01),
            EndDate = new DateTime(2025, 12, 31),
            DueDate = new DateTime(2026, 03, 31),
            Amount = 1500000.00m,
            CreatedBy = "System",
            CreatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
            UpdatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
            UpdatedBy = "System"


        },
        new FinancialYear
        {
            Id = Guid.Parse("cc7a634d-9b23-431a-9095-9c4f2a2724c1"),
            Year = 2026,
            StartDate = new DateTime(2026, 01, 01),
            EndDate = new DateTime(2026, 12, 31),
            DueDate = new DateTime(2027, 03, 31),
            Amount = 2000000.00m,
            CreatedBy = "System",
            CreatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
            UpdatedAt =  DateTime.Parse("2025-05-23T08:11:48.487"), 
            UpdatedBy = "System"
        }
            );
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Contexts.SeedData
{
    public static class LookUpTypeSeedData
    {
        public static void Seed(EntityTypeBuilder<LookUpType> builder)
        {
            builder.HasData(
                new LookUpType
                {
                    Id = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"),
                    Name = "DatabrokerStatus",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 23, 0, 21, 37, 120)
                },
                new LookUpType
                {
                    Id = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"),
                    Name = "PaymentType",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 25, 16, 18, 35, 383)
                },
                new LookUpType
                {
                    Id = Guid.Parse("eda48655-b043-4ac8-9a8e-5513886f1747"),
                    Name = "PaymentStatus",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 23, 8, 13, 16)
                },
                new LookUpType
                {
                    Id = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"),
                    Name = "ConsumerRecordStatus",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 23, 8, 19, 56)
                },
                new LookUpType
                {
                    Id = Guid.Parse("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"),
                    Name = "Notes",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 26, 1, 11, 52)
                },
                new LookUpType
                {
                    Id = Guid.Parse("6d956979-b408-469e-b44c-d357e8324acc"),
                    Name = "CommunicationType",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 23, 8, 10, 38)
                },
                new LookUpType
                {
                    Id = Guid.Parse("723ed385-b45e-4c49-9307-dc594485736d"),
                    Name = "QuestionsAnswersStatus",
                    IsActive = true,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 5, 23, 9, 31, 19)
                },
                 new LookUpType
                 {
                     Id = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"),
                     Name = "QuestionType",
                     IsActive = true,
                     CreatedBy = "System",
                     CreatedAt = new DateTime(2025, 6, 05, 9, 31, 19)
                 },
                  new LookUpType
                  {
                      Id = Guid.Parse("cd849b5b-89f5-484f-8c96-8294c956d3b7"),
                      Name = "Country",
                      IsActive = true,
                      CreatedBy = "System",
                      CreatedAt = new DateTime(2025, 6, 05, 9, 31, 19)
                  },
                   new LookUpType
                   {
                       Id = Guid.Parse("e8708f99-36a0-4e39-ae1f-1daa2deab6d6"),
                       Name = "State",
                       IsActive = true,
                       CreatedBy = "System",
                       CreatedAt = new DateTime(2025, 6, 05, 9, 31, 19)
                   }
            );
        }
    }
}
using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CPPA.Persistence.Contexts.SeedData
{
    public static class LookUpCodeSeedData
    {
        public static void Seed(EntityTypeBuilder<LookUpCode> builder)
        {
            builder.HasData(
                    //CommunicationType
                    new LookUpCode { Id = Guid.Parse("5911ada3-5877-4686-a44e-bb3e3624cdf7"), StatusTypeId = Guid.Parse("6d956979-b408-469e-b44c-d357e8324acc"), CodeName = "Email", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:11:48.487") },
                    new LookUpCode { Id = Guid.Parse("31416813-617e-4b17-a8f7-5069779af667"), StatusTypeId = Guid.Parse("6d956979-b408-469e-b44c-d357e8324acc"), CodeName = "Sms", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:11:48.487") },

                    //ConsumerRecordStatus
                    new LookUpCode { Id = Guid.Parse("a0199a72-3161-451b-8748-96cf8ea31fbc"), StatusTypeId = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"), CodeName = "Ready", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:24:15.080") },
                    new LookUpCode { Id = Guid.Parse("14518f97-caa9-44b9-a0f0-b75810767256"), StatusTypeId = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"), CodeName = "NotReady", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:24:15.080") },
                    new LookUpCode { Id = Guid.Parse("a4d03dc4-2620-49d6-8648-5678001f5128"), StatusTypeId = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"), CodeName = "Deleted", Order = 3, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:24:15.080") },
                    new LookUpCode { Id = Guid.Parse("806eb1bb-e2a9-41b0-8ff0-e7dde3f3faab"), StatusTypeId = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"), CodeName = "Breakdown", Order = 4, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:24:15.080") },
                    new LookUpCode { Id = Guid.Parse("9e517a0b-da36-4395-a1a7-b8e35b9f7997"), StatusTypeId = Guid.Parse("828ea995-78b6-4799-8349-736952a0a8d1"), CodeName = "Missing", Order = 5, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:24:15.080") },

                    //DatabrokerStatus                    
                    new LookUpCode { Id = Guid.Parse("0d892679-8be0-4284-ae0e-a1c3db945694"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Active", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("a598d98e-0200-4939-acfb-339b34b7ea35"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Inactive", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("d9bad653-4943-4800-ac5e-a984ef8fdf6e"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "PendingApproval", Order = 3, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("943df76d-d5ed-4238-bfa4-f068f0346c26"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "PendingRegistration", Order = 4, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("b512a2c3-3a95-49ee-90e0-8e89314e4ace"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "PendingPayment", Order = 5, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("a4d82879-e4f1-4dad-b23f-6e8c6aeb57bd"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Suspended", Order = 6, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("603bec57-f00e-4204-869d-8a8a17f2c975"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Registered", Order = 7, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("5c39d248-1442-433e-aba2-527f393e2eec"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Paid", Order = 8, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },
                    new LookUpCode { Id = Guid.Parse("508aaa20-c5c1-41a0-81eb-bf98ae1b62f0"), StatusTypeId = Guid.Parse("325bfa7f-c307-4dcb-926f-000054a448df"), CodeName = "Approved", Order = 9, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T00:25:52.140") },

                    //Notes
                    new LookUpCode { Id = Guid.Parse("9162eb6d-fb0c-46a0-87f6-fa74d0623e7c"), StatusTypeId = Guid.Parse("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"), CodeName = "Offical Notes", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-26T01:15:18.543") },
                    new LookUpCode { Id = Guid.Parse("eb2bb848-da72-48fd-b034-efff753ecf43"), StatusTypeId = Guid.Parse("060ae4c1-43ec-4c3b-9576-a7c0e41cf20f"), CodeName = "Administrative Notes:", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-26T01:15:18.553") },

                    //PaymentStatus
                    new LookUpCode { Id = Guid.Parse("71a85871-7c6d-4976-9ba8-6a4d674928a5"), StatusTypeId = Guid.Parse("eda48655-b043-4ac8-9a8e-5513886f1747"), CodeName = "NotPaid", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:17:15.750") },
                    new LookUpCode { Id = Guid.Parse("6f474b53-fbfb-4fba-a48f-e9ae615af889"), StatusTypeId = Guid.Parse("eda48655-b043-4ac8-9a8e-5513886f1747"), CodeName = "PartiallyPaid", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T08:17:15.750") },

                    //PaymentType
                    new LookUpCode { Id = Guid.Parse("25f947da-4e1b-40ff-b0e6-c2fc7130e343"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "CreditCard", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.143") },
                    new LookUpCode { Id = Guid.Parse("2a9e06cf-5916-4347-bd2e-4fb89fd64ba4"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "DebitCards", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.167") },
                    new LookUpCode { Id = Guid.Parse("aac953b4-69bd-4161-a878-2dfbdfe1f474"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "Cash", Order = 3, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.177") },
                    new LookUpCode { Id = Guid.Parse("a10d69f6-f459-4014-b747-fcec6d668306"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "BankTransfer", Order = 4, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.177") },
                    new LookUpCode { Id = Guid.Parse("097ec047-b860-44de-9094-834c1f75b651"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "Checks", Order = 5, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.180") },
                    new LookUpCode { Id = Guid.Parse("4088ab3b-49d3-4dce-8aef-f657f14636e0"), StatusTypeId = Guid.Parse("69205a4f-a16a-47ba-a3d8-206a22326b0b"), CodeName = "eChecks", Order = 6, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-25T16:33:47.180") },

                    //QuestionsAnswersStatus
                    new LookUpCode { Id = Guid.Parse("0da9284f-8140-4445-a2ca-dfde4a27dc20"), StatusTypeId = Guid.Parse("723ed385-b45e-4c49-9307-dc594485736d"), CodeName = "Answered", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("a72350a4-e9a4-481c-9d7f-0c5673cbbf5c"), StatusTypeId = Guid.Parse("723ed385-b45e-4c49-9307-dc594485736d"), CodeName = "NotAnswered", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("c96e5c0d-d19b-47d8-a32f-5b1ff742fd5d"), StatusTypeId = Guid.Parse("723ed385-b45e-4c49-9307-dc594485736d"), CodeName = "Reviewed", Order = 3, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },

                    //QuestionsAnswersType
                    new LookUpCode { Id = Guid.Parse("10ab5f4f-85c4-4c95-bbbc-f249d446dcb6"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Checkbox", Order = 1, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("8babf7d6-482c-4b6e-8387-d54a1f048415"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Date", Order = 2, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("7c0f9113-0d8e-48e6-a5b1-6cfd9d2c1d06"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Hyperlink", Order = 3, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Lable", Order = 4, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("cc656f94-5832-4ec8-bba5-dc642721a62d"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Number", Order = 5, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("452d8697-4e15-47e8-a1b1-a838cffd0b0e"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Textarea", Order = 6, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") },
                    new LookUpCode { Id = Guid.Parse("1b7bea06-dd3b-4683-8415-652533bd6596"), StatusTypeId = Guid.Parse("3066b52b-82d7-4445-a3cf-9c3d42ef4fde"), CodeName = "Textbox", Order = 7, IsActive = true, CreatedBy = "System", CreatedAt = DateTime.Parse("2025-05-23T09:33:55.157") }
            );
        }
    }
}
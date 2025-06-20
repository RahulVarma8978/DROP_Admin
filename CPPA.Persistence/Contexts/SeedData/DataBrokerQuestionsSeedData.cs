using CPPA.Domain.Entities.CpaaAdmin;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Persistence.Contexts.SeedData
{
    internal class DataBrokerQuestionsSeedData
    {
        public static void Seed(EntityTypeBuilder<DataBrokerQuestion> builder)
        {
            builder.HasData(
                new DataBrokerQuestion
                {
                    Id = Guid.Parse("2f48ddf7-2815-483a-be9c-b710fd075703"),
                    FinancialYearId= Guid.Parse("aa1d3c92-bb8e-4bc7-b8de-f5414e2a2b35"),
                    QuestionText= "<p>\r\n\tProvide a link to a page on the data broker's primary website that contains details on how consumers can exercise their CPPA rights, including all of the following:\r\n</p>\r\n<ul>\r\n\t<li>\r\n\t\tDelete personal information\r\n\t</li>\r\n\t<li>\r\n\t\tCorrect inaccurate personal information\r\n\t</li>\r\n\t<li>\r\n\t\tKnow what personal information is being collected and how to access that personal information\r\n\t</li>\r\n\t<li>\r\n\t\tKnow what personal information is being sold or shared and to whom\r\n\t</li>\r\n\t<li>\r\n\t\tOpt out of the sale or sharing of personal information\r\n\t</li>\r\n\t<li>\r\n\t\tLimit the use and disclosure of sensitive personal information\r\n\t\t<br>\r\n\t\t\t<strong>\r\n\t\t\t\tNote:\r\n\t\t\t</strong>\r\n\t\t\tPer Cal. Civ. Code § 1798.99.82(b)(2)(G) - the linked page may not make use of dark patterns. Cal. Code Regs § 7603(b). All website links and email addresses provided must be accurate and functioning.\r\n\t\t</br>\r\n\t</li>\r\n</ul>\r\n",
                    QuestionTypeId= DataBrokerQuestionTypeIds.Hyperlink,
                    HasParentQuestion=false,
                    IsRequired=false,
                    ParentQuestionId=null,
                    Condition=null,
                    ConditionValue=null,
                    PageNumber=2,
                    Orderby=1,
                    CreatedBy = "System",
                    CreatedAt = new DateTime(2025, 6, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                 new DataBrokerQuestion
                 {
                     Id = Guid.Parse("13aac707-fb86-4db3-b084-492448e62a72"),
                     FinancialYearId = Guid.Parse("aa1d3c92-bb8e-4bc7-b8de-f5414e2a2b35"),
                     QuestionText = "<strong>\r\n\tSelect all that apply\r\n</strong>",
                     QuestionTypeId = DataBrokerQuestionTypeIds.Label,
                     HasParentQuestion = false,
                     IsRequired = false,
                     ParentQuestionId = null,
                     Condition = null,
                     ConditionValue = null,
                     PageNumber = 2,
                     Orderby = 2,
                     CreatedBy = "System",
                     CreatedAt = new DateTime(2025, 6, 5, 0, 0, 0, DateTimeKind.Utc)



                 }
            );
        }
    }
}

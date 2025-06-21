using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.Application.Mappings
{
    public class LimitedDepthQuestionResolver : IValueResolver<DataBrokerQuestion, DataBrokerQuestionDto, DataBrokerQuestionDto>
    {
        public DataBrokerQuestionDto Resolve(DataBrokerQuestion source, DataBrokerQuestionDto destination, DataBrokerQuestionDto destMember, ResolutionContext context)
        {
            // Only 1 level of parent
            if (source.ParentQuestion != null)
            {
                return new DataBrokerQuestionDto
                {
                    Id = source.ParentQuestion.Id,
                    Condition = source.Condition,
                    ConditionValue = source.ConditionValue,
                    FinancialYearId = source.FinancialYearId,
                    HasParentQuestion = source.HasParentQuestion,
                    IsRequired = source.IsRequired,
                    Orderby = source.Orderby,
                    PageNumber = source.PageNumber,
                    ParentQuestionId = source.ParentQuestionId,
                    QuestionText = source.QuestionText,
                    QuestionTypeId = source.QuestionTypeId
                };
            }
            return null;
        }
    }
}

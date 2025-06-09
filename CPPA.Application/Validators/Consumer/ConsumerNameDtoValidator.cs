using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

namespace CPPA.Application.Validators.Consumers
{
    public class ConsumerNameDtoValidator : AbstractValidator<ConsumerNameDto>
    {
        public ConsumerNameDtoValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
        }
    }
}

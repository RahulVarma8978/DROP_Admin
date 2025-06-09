using FluentValidation;

namespace CPPA.Application.Common.Validators
{
    public abstract class BaseValidator<T> : AbstractValidator<T>
    {
        protected BaseValidator()
        {
            // Common rules can be placed here
        }
    }
}

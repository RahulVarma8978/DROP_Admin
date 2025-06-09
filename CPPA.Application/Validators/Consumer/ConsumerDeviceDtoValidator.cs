using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

namespace CPPA.Application.Validators.Consumers
{
    public class ConsumerDeviceDtoValidator : AbstractValidator<ConsumerDeviceDto>
    {
        public ConsumerDeviceDtoValidator()
        {
            RuleFor(x => x.DeviceIdentifier).NotEmpty();
        }
    }
}

using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Security;
using MediatR;

namespace CPPA.Application.Common.Behaviors
{
    public class HashingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestType = request.GetType();
            if (requestType.IsGenericType &&
                (requestType.Name.StartsWith("CreateEntityCommand") || requestType.Name.StartsWith("UpdateEntityCommand")))
            {
                var dtoProperty = requestType.GetProperty("Dto");
                var dto = dtoProperty?.GetValue(request);

                try
                {
                    if (dto is ConsumerCreateDto consumerCreateDto)
                    {
                        ConsumerCreateDtoHash.HashAllFields(consumerCreateDto, PartialHashService.ComputePartialHash);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerReadDto consumerReadDto)
                    {
                        // Handle ConsumerReadDto for UpdateEntityCommand<Consumer, ConsumerReadDto>
                        ConsumerCreateDtoHash.HashAllFields(consumerReadDto, PartialHashService.ComputePartialHash);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerNameDto consumerNameDto)
                    {
                        // Hash individual ConsumerNameDto
                        if (!string.IsNullOrWhiteSpace(consumerNameDto.FirstName))
                            consumerNameDto.FirstName = PartialHashService.ComputePartialHash(consumerNameDto.FirstName);
                        if (!string.IsNullOrWhiteSpace(consumerNameDto.MiddleName))
                            consumerNameDto.MiddleName = PartialHashService.ComputePartialHash(consumerNameDto.MiddleName);
                        if (!string.IsNullOrWhiteSpace(consumerNameDto.LastName))
                            consumerNameDto.LastName = PartialHashService.ComputePartialHash(consumerNameDto.LastName);
                        if (!string.IsNullOrWhiteSpace(consumerNameDto.Suffix))
                            consumerNameDto.Suffix = PartialHashService.ComputePartialHash(consumerNameDto.Suffix);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerEmailDto consumerEmailDto)
                    {
                        // Hash individual ConsumerEmailDto
                        if (!string.IsNullOrWhiteSpace(consumerEmailDto.Email))
                            consumerEmailDto.Email = PartialHashService.ComputePartialHash(consumerEmailDto.Email);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerPhoneDto consumerPhoneDto)
                    {
                        // Hash individual ConsumerPhoneDto
                        if (!string.IsNullOrWhiteSpace(consumerPhoneDto.PhoneNumber))
                            consumerPhoneDto.PhoneNumber = PartialHashService.ComputePartialHash(consumerPhoneDto.PhoneNumber);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerMAIDDto consumerMaidDto)
                    {
                        // Hash individual ConsumerDeviceDto
                        if (!string.IsNullOrWhiteSpace(consumerMaidDto.MAID))
                            consumerMaidDto.MAID = PartialHashService.ComputePartialHash(consumerMaidDto.MAID);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerVINDto consumerVinDto)
                    {
                        // Hash individual ConsumerDeviceDto
                        if (!string.IsNullOrWhiteSpace(consumerVinDto.VIN))
                            consumerVinDto.VIN = PartialHashService.ComputePartialHash(consumerVinDto.VIN);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerTVIDDto consumerTvidDto)
                    {
                        // Hash individual ConsumerDeviceDto
                        if (!string.IsNullOrWhiteSpace(consumerTvidDto.TVID))
                            consumerTvidDto.TVID = PartialHashService.ComputePartialHash(consumerTvidDto.TVID);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerZipCodeDto consumerZipCodeDto)
                    {
                        // Hash individual ConsumerZipCodeDto
                        if (!string.IsNullOrWhiteSpace(consumerZipCodeDto.ZipCode))
                            consumerZipCodeDto.ZipCode = PartialHashService.ComputePartialHash(consumerZipCodeDto.ZipCode);
                        dtoProperty?.SetValue(request, dto);
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid data format. Please ensure all fields are correctly formatted.");
                }
            }
            return await next();
        }
    }
}
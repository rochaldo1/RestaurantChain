using MediatR;
using Microsoft.Extensions.Logging;
using OfficeOpenXml.Packaging.Ionic.Zip;
using RestaurantChain.DomainServices.Contracts;
using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.DomainServices.StreetHandlers.Commands.CreateStreet.Contracts;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.CreateStreet
{
    internal class CreateStreetCommandInternalHandler : IRequestHandler<CreateStreetCommandInternal, int>
    {
        private readonly IStreetsRepository _streetsRepository;
        private readonly ILogger _logger;

        public CreateStreetCommandInternalHandler(IStreetsRepository streetsRepository, ILogger<CreateStreetCommandInternalHandler> logger)
        {
            _streetsRepository = streetsRepository;
            _logger = logger;
        }

        public async Task<int> Handle(CreateStreetCommandInternal request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                throw new BadReadException("Пустой запрос");
            }
            if (request.Street is null)
            {
                throw new BadRequestException("Street is null");
            }
            if (string.IsNullOrEmpty(request.Street.StreetName))
            {
                throw new BadRequestException("Street name is null or empty");
            }

            int result = await _streetsRepository.CreateAsync(request.Street, cancellationToken);

            _logger.LogInformation($"Created street {request.Street.StreetName} by id {result}");

            return result;
        }
    }
}

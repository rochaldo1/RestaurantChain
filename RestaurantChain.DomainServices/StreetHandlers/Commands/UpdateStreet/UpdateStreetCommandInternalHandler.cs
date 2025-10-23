using MediatR;
using Microsoft.Extensions.Logging;
using RestaurantChain.DomainServices.Contracts;
using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.DomainServices.StreetHandlers.Commands.UpdateStreet.Contracts;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.UpdateStreet
{
    internal class UpdateStreetCommandInternalHandler : IRequestHandler<UpdateStreetCommandInternal>
    {
        private readonly IStreetsRepository _streetsRepository;
        private readonly ILogger _logger;

        public UpdateStreetCommandInternalHandler(IStreetsRepository streetsRepository, ILogger<UpdateStreetCommandInternalHandler> logger)
        {
            _streetsRepository = streetsRepository;
            _logger = logger;
        }

        public async Task Handle(UpdateStreetCommandInternal request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                throw new BadRequestException("Пустой запрос");
            }
            if (request.Street is null)
            {
                throw new BadRequestException("Street is null");
            }
            if (string.IsNullOrEmpty(request.Street.StreetName))
            {
                throw new BadRequestException("Street name is null or empty");
            }
            if (request.Street.Id <= 0)
            {
                throw new BadRequestException("Wrong street id");
            }

            await _streetsRepository.UpdateAsync(request.Street, cancellationToken);

            _logger.LogInformation($"Updated street by id {request.Street.Id}");
        }
    }
}

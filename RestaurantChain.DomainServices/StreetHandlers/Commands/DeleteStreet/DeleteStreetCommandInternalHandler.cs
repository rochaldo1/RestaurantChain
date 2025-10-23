using MediatR;
using Microsoft.Extensions.Logging;
using RestaurantChain.DomainServices.Contracts;
using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.DomainServices.StreetHandlers.Commands.DeleteStreet.Contracts;
using RestaurantChain.DomainServices.StreetHandlers.Commands.UpdateStreet.Contracts;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.DeleteStreet
{
    internal class DeleteStreetCommandInternalHandler : IRequestHandler<DeleteStreetCommandInternal>
    {
        private readonly IStreetsRepository _streetsRepository;
        private readonly ILogger _logger;

        public DeleteStreetCommandInternalHandler(IStreetsRepository streetsRepository, ILogger<DeleteStreetCommandInternalHandler> logger)
        {
            _streetsRepository = streetsRepository;
            _logger = logger;
        }

        public async Task Handle(DeleteStreetCommandInternal request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                throw new BadRequestException("Пустой запрос");
            }
            if (request.Id <= 0)
            {
                throw new BadRequestException("Wrong street id");
            }

            var domainStreet = await _streetsRepository.GetAsync(request.Id, cancellationToken);
            if (domainStreet == null)
            {
                throw new NotFoundException(request.Id);
            }

            await _streetsRepository.DeleteAsync(request.Id, cancellationToken);

            _logger.LogInformation($"Deleted street by id {request.Id}");
        }
    }
}

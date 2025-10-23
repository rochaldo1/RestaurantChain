using MediatR;
using Microsoft.Extensions.Logging;
using RestaurantChain.Domain.Models;
using RestaurantChain.DomainServices.Contracts;
using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreet.Contracts;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreet
{
    internal class GetStreetQueryInternalHandler : IRequestHandler<GetStreetQueryInternal, Streets>
    {
        private readonly IStreetsRepository _streetsRepository;
        private readonly ILogger _logger;

        public GetStreetQueryInternalHandler(IStreetsRepository streetsRepository, ILogger<GetStreetQueryInternalHandler> logger)
        {
            _streetsRepository = streetsRepository;
            _logger = logger;
        }

        public async Task<Streets> Handle(GetStreetQueryInternal request, CancellationToken cancellationToken)
        {
            if (request is null)
            {
                throw new BadRequestException("Пустой запрос");
            }
            if (request.Id <= 0)
            {
                throw new BadRequestException("Id <= 0");
            }

            var domainStreet = await _streetsRepository.GetAsync(request.Id, cancellationToken);

            if (domainStreet == null)
            {
                throw new NotFoundException(request.Id);
            }

            _logger.LogInformation($"Returned street by id = {request.Id}");

            return domainStreet;
        }
    }
}

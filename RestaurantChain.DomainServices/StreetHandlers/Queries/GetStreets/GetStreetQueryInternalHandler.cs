using MediatR;
using Microsoft.Extensions.Logging;
using RestaurantChain.Domain.Models;
using RestaurantChain.DomainServices.Contracts;
using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreets.Contracts;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreets
{
    internal class GetStreetQueryInternalHandler : IRequestHandler<GetStreetsQueryInternal, IReadOnlyCollection<Streets>>
    {
        private readonly IStreetsRepository _streetsRepository;
        private readonly ILogger _logger;

        public GetStreetQueryInternalHandler(IStreetsRepository streetsRepository, ILogger<GetStreetQueryInternalHandler> logger)
        {
            _streetsRepository = streetsRepository;
            _logger = logger;
        }

        public async Task<IReadOnlyCollection<Streets>> Handle(GetStreetsQueryInternal request, CancellationToken cancellationToken)
        {
            if(request is null)
            {
                throw new BadRequestException("Пустой запрос");
            }

            var domainStreets = await _streetsRepository.ListAsync(cancellationToken);

            _logger.LogInformation("Returned list of streets");

            return domainStreets;
        }
    }
}

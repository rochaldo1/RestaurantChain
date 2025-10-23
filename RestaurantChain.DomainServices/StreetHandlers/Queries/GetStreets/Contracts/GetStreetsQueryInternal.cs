using MediatR;
using RestaurantChain.Domain.Models;

namespace RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreets.Contracts
{
    public class GetStreetsQueryInternal : IRequest<IReadOnlyCollection<Streets>>
    {
    }
}

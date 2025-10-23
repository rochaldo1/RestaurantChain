using MediatR;
using RestaurantChain.Domain.Models;

namespace RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreet.Contracts
{
    public class GetStreetQueryInternal : IRequest<Streets>
    {
        public int Id { get; set; }
    }
}

using MediatR;
using RestaurantChain.Domain.Models;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.CreateStreet.Contracts
{
    public class CreateStreetCommandInternal : IRequest<int>
    {
        public Streets Street { get; set; }
    }
}

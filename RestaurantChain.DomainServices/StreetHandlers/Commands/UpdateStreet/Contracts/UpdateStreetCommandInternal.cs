using MediatR;
using RestaurantChain.Domain.Models;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.UpdateStreet.Contracts
{
    public class UpdateStreetCommandInternal : IRequest
    {
        public Streets Street { get; set; }
    }
}

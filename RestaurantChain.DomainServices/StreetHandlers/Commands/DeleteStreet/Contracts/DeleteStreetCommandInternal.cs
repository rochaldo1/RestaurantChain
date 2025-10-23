using MediatR;

namespace RestaurantChain.DomainServices.StreetHandlers.Commands.DeleteStreet.Contracts
{
    public class DeleteStreetCommandInternal : IRequest
    {
        public int Id { get; set; }
    }
}

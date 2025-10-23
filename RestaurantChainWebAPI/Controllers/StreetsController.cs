using MediatR;
using Microsoft.AspNetCore.Mvc;
using RestaurantChain.DomainServices.StreetHandlers.Commands.CreateStreet.Contracts;
using RestaurantChain.DomainServices.StreetHandlers.Commands.DeleteStreet.Contracts;
using RestaurantChain.DomainServices.StreetHandlers.Commands.UpdateStreet.Contracts;
using RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreet.Contracts;
using RestaurantChain.DomainServices.StreetHandlers.Queries.GetStreets.Contracts;
using RestaurantChain.WebAPI.Converter;
using RestaurantChain.WebAPI.DTO;

namespace RestaurantChainWebAPI.Controllers
{
    [ApiController]
    [Route("api/streets")]
    public class StreetsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StreetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Получить список улиц.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<APIResponse<List<StreetDto>>> GetListStreets(CancellationToken cancellationToken)
        {
            var mediatorRequest = new GetStreetsQueryInternal();
            var domainStreets = await _mediator.Send(mediatorRequest, cancellationToken);
            var dtoStreets = domainStreets.Select(x => x.ToDto()).ToList();

            return new APIResponse<List<StreetDto>>(dtoStreets);
        }

        /// <summary>
        /// Получить улицу.
        /// </summary>
        /// <returns></returns>
        [HttpGet("{street_id}")]
        public async Task<APIResponse<StreetDto>> GetStreet([FromRoute(Name = "street_id")] int streetId, CancellationToken cancellationToken)
        {
            var mediatorRequest = new GetStreetQueryInternal { Id = streetId };
            var domainStreet = await _mediator.Send(mediatorRequest, cancellationToken);

            return new APIResponse<StreetDto>(domainStreet.ToDto());
        }

        /// <summary>
        /// Создать улицу.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<int>> CreateStreet([FromBody] PostStreetDto request, CancellationToken cancellationToken)
        {
            var domainStreet = request.ToDomain();
            var mediatorRequest = new CreateStreetCommandInternal { Street = domainStreet };
            var result = await _mediator.Send(mediatorRequest, cancellationToken);

            return new APIResponse<int>(result);
        }

        /// <summary>
        /// Обновить улицу.
        /// </summary>
        /// <returns></returns>
        [HttpPatch("{street_id}")]
        public async Task<APIResponse> UpdateStreet([FromBody] PostStreetDto request, [FromRoute(Name = "street_id")] int streetId, CancellationToken cancellationToken)
        {
            var domainStreet = request.ToDomain();
            domainStreet.Id = streetId;
            var mediatorRequest = new UpdateStreetCommandInternal { Street = domainStreet };
            await _mediator.Send(mediatorRequest, cancellationToken);

            return new APIResponse();
        }

        /// <summary>
        /// Удалить улицу.
        /// </summary>
        /// <returns></returns>
        [HttpDelete("{street_id}")]
        public async Task<APIResponse> DeleteStreet([FromRoute(Name = "street_id")] int streetId, CancellationToken cancellationToken)
        {
            var mediatorRequest = new DeleteStreetCommandInternal { Id = streetId };
            await _mediator.Send(mediatorRequest, cancellationToken);

            return new APIResponse();
        }
    }
}

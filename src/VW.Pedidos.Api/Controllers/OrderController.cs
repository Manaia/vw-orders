using System.Net;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Contract.Order.Delete.Request;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Contract.Order.List.Request;
using VW.Pedidos.Contract.Order.Update.Request;

namespace VW.Pedidos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ListOrderQueryResult>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get()
        {
            var queryRequest = new ListOrderQueryRequest();

            var queryResult = await _mediator.Send(queryRequest);

            return Ok(queryResult);
        }

        [HttpGet("{orderId}")]
        [ProducesResponseType(typeof(GetOrderQueryResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([FromRoute] Guid orderId)
        {
            var queryRequest = new GetOrderQueryRequest(orderId);

            var queryResult = await _mediator.Send(queryRequest);

            if (queryResult is null)
                return NoContent();

            return Ok(queryResult);
        }

        [HttpPost]
        [ProducesResponseType(typeof(InsertOrderCommandResult), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Insert([FromBody] InsertOrderCommandRequest commandRequest)
        {
            var commandResult = await _mediator.Send(commandRequest);

            return CreatedAtAction(nameof(Get), new { commandResult.OrderId }, commandResult);
        }

        [HttpPut("{orderId}")]
        [ProducesResponseType(typeof(UpdateOrderCommandResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Update([FromRoute] Guid orderId, [FromBody] UpdateOrderCommandRequest commandRequest)
        {
            commandRequest.SetOrderId(orderId);

            var commandResult = await _mediator.Send(commandRequest);

            return Ok(commandResult);
        }

        [HttpDelete("{orderId}")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute] Guid orderId)
        {
            var commandRequest = new DeleteOrderCommandRequest(orderId);

            await _mediator.Send(commandRequest);

            return NoContent();
        }
    }
}
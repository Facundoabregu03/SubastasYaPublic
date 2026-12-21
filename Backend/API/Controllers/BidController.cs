using Application.Features.Bids.Commands;
using Application.Features.Bids.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BidController: Controller
    {
        private readonly IMediator _mediator;
        public BidController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("create")]
        public async Task<IActionResult> Add([FromBody] CreateBidCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { Message = "Puja registrada correctamente"});
        }
        [HttpGet("subasta/{id}")]
        public async Task<IActionResult> GetBidsByAuctionId(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetBidsByAuctionIdQuery(id));
            return Ok(result);
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetBidsByUserId(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetBidsByUserIdQuery(),ct);
            return Ok(result);
        }
    }
}

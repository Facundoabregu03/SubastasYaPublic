using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Auctions.Commands;
using Application.Features.Auctions.Queries;
using Application.DTOs.Auction;
using API.Models;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuctionController(IMediator mediator)
        {
            _mediator=mediator;
        }
        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromForm] CreateAuctionRequest request)
        { 
                await using var stream = request.Image.OpenReadStream();
            var command = new CreateAuctionCommand(request.Title, request.Description, request.BasePrice, request.MinimumIncrement, request.StartDate
                , request.FinishDate, request.CategoryId, stream, request.Image.FileName, request.Image.ContentType);

            var result = await _mediator.Send(command);
            return Ok(new { Message = "Subasta creada con exito ", id = result });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetByIdAuctionQuery(id));
            return Ok(result);
        }
        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateAuctionCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { Message = $"La subasta {result} actualizado correctamente" });
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllAuctionsQuery());
            return Ok(result);
        }
        [HttpGet("allactive")]
        public async Task<IActionResult> GetAllActive()
        {
            var result = await _mediator.Send(new GetAllAuctionsActiveQuery());
            return Ok(result);
        }
        [HttpGet("allforhome")]
        public async Task<IActionResult> GetAllForHome()
        {
            var result = await _mediator.Send(new GetAuctionsForHomeQuery());
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DownAuctionCommand(id));
            return Ok(new { message = $"La subasta con id:[{result}] Fue dada de baja" });
        }
        [HttpGet]
        public async Task<ActionResult<PagedResult<AuctionCardFilterModel>>> GetAuctions(
            [FromQuery] string? title,
            [FromQuery] string? status,
            [FromQuery] int? categoryId,
            [FromQuery] decimal? priceMin,
            [FromQuery] decimal? priceMax,
            [FromQuery] string? order,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12
        )
        {
            var result = await _mediator.Send(new GetAuctionsQuery(title,
                status, categoryId, priceMin, priceMax, order, page, pageSize));

            return Ok(result);
        }
        [HttpGet("user")]
        public async Task<IActionResult> GetAuctionsByUser(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAuctionsByUserQuery(), ct);
            return Ok(result);
        }
    }
}

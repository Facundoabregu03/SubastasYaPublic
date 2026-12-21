using Application.DTOs.Wallet;
using Application.Features.Wallets.Commands;
using Application.Features.Wallets.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : Controller
    {
        private readonly IMediator _mediator;
        public WalletController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("me")]
        public async Task<ActionResult<WalletDto>> GetMeWallet(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetWalletByUserUidQuery(), ct);
            return Ok(result);
        }
        [HttpPost("deposit")]
        public async Task<IActionResult> DepositMoney([FromBody] DepositMoneyCommand command, CancellationToken ct)
        {
            Console.WriteLine($"BilleteraController: Iniciando deposito de {command.Amount}.");
            await _mediator.Send(command, ct);
            return Ok($"El dinero se deposito en la cuenta.");
        }
        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var result = await _mediator.Send(new GetTransactionsByUserUidQuery());
            return Ok(result);
        }
    }
}

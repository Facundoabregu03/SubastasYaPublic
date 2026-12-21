using Application.DTOs.Wallet;
using MediatR;

namespace Application.Features.Wallets.Queries
{
    public record GetWalletByUserUidQuery(): IRequest<WalletDto?>;

}

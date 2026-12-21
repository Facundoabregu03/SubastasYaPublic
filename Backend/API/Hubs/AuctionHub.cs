using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
namespace API.Hubs
{
   
    public class AuctionHub : Hub
    {
        [Authorize]
        public async Task InAuction(int auctionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GroupAuctions(auctionId));
        }
        [Authorize]
        public async Task ExitAuction(int auctionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupAuctions(auctionId));
        }
        public static string GroupAuctions(int auctionId)
        {
            return $"subasta-{auctionId}";

        } 

    }
}

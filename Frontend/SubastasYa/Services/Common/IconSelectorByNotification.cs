using MudBlazor;
using SubastasYa.Models.Common;

namespace SubastasYa.Services.Common
{
    public static class IconSelectorByNotification
    {
        public static string GetIcon(string notificationType)
        {
            return notificationType switch
            {
                TypeNotifications.AuctionFinishedWin => Icons.Material.TwoTone.EmojiEvents,
                TypeNotifications.AuctionFinishedLoss => Icons.Material.TwoTone.SentimentDissatisfied,
                TypeNotifications.NewBid => Icons.Material.TwoTone.Gavel,
                TypeNotifications.Outbid => Icons.Material.TwoTone.TrendingUp,
                TypeNotifications.AuctionLastThirtyMinutesWinning => Icons.Material.TwoTone.AccessTime,
                TypeNotifications.AuctionLastThirtyMinutesLosing => Icons.Material.TwoTone.AccessTime,
                TypeNotifications.AuctionAwarded => Icons.Material.TwoTone.AddChart,
                _ => Icons.Material.TwoTone.Notifications
            };
        }
    }
}

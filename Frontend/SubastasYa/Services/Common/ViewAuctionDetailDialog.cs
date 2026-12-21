using MudBlazor;
using SubastasYa.Components.Dialogs;

namespace SubastasYa.Services.Common
{
    public static class ViewAuctionDetailDialog
    {
        public static Task ShowViewAuctionDetailDialogAsync(this IDialogService dialogService, int auctionId)
        {
            var parameters = new DialogParameters<AuctionsDetailsDialog>
        {
            { x => x.AuctionId, auctionId }
        };

            var options = new DialogOptions
            {
                MaxWidth = MaxWidth.Medium,
                FullWidth = true,
                CloseButton = true
            };

            return dialogService.ShowAsync<AuctionsDetailsDialog>(
                "Detalle de la subasta",
                parameters,
                options);
        }
    }
}

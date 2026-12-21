using MudBlazor;
using SubastasYa.Models.Common;

namespace SubastasYa.Services.Common
{
    public static class ColorSelecter
    {
        public static Color ColorByStatus(string Status) => Status
        switch
        {
            StatusAuction.Schedule => Color.Info,
            StatusAuction.Active => Color.Success,
            StatusAuction.Finished => Color.Warning,
            StatusAuction.Deserted => Color.Error,
            _ => Color.Primary
        };
    }
}

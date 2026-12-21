using System.Globalization;

namespace SubastasYa.Services.Common
{
    public static class FormatHelper
    {
        public static readonly CultureInfo Argentina = new("es-AR");
        public static string FormatCurrency(decimal amount) =>
            amount.ToString("C2", Argentina);

        public static string FormatDate(DateTime date) =>
            date.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss", Argentina);
    }

}

using SubastasYa.Models.Common;

namespace SubastasYa.Services.Common
{
    public static class TimeRemainingHelper
    {
        public static string TimeRemaining(DateTime date)
        {
            TimeSpan time = date-DateTime.UtcNow;
            if (time<TimeSpan.Zero)
            {
                return StatusAuction.Finished;
            }
            return time.TotalDays >= 1 ? $"{(int)time.TotalDays} dias {time.Hours}hs" : $"{time.Hours:00}hs {time.Minutes:00}m {time.Seconds:00}s";
        }
    }
}

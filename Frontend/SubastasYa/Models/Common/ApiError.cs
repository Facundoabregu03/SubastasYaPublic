namespace SubastasYa.Models.Common
{
    public record ApiError(int StatusCode, string Message, Dictionary<string, string[]>? Errors);
}

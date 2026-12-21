namespace Application.Services;
public static class FormatService
{
    public static string Anonimizar(string username)
        {
            if(string.IsNullOrWhiteSpace(username)) return "***";
            return username.Length <= 4 ? $"{username}***": $"{username[..4]}***";
        }
} 
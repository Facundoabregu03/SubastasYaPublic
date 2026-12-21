using SubastasYa.Models.Common;

namespace SubastasYa.Services.Common
{
        public static class HttpResponseExtensions
        {
            public static async Task EnsureApiSuccessAsync(this HttpResponseMessage response)
            {
                if (response.IsSuccessStatusCode) return;
                ApiError? apiError = null;
                try
                {
                    apiError = await response.Content.ReadFromJsonAsync<ApiError>();
                }
                catch
                {
                }
                throw new ApiException(BuildErrorMessage(apiError), (int)response.StatusCode, apiError?.Errors);
            }
            private static string BuildErrorMessage(ApiError? error)
            {
                if (error?.Errors is { Count:>0 })
                {
                    var details = error.Errors.SelectMany(e => e.Value);
                    return string.Join("", details);
                }
                return error?.Message ?? "An error occurred";
            }
        }
    }

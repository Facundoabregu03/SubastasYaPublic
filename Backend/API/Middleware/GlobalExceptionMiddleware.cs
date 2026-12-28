using API.Models;
using Application.Common.Exceptions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment environment)
        {
            _next=next;
            _logger=logger;
            _environment=environment;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int statusCode;
            string message;
            IDictionary<string, string[]>? errors=null;
            switch (exception)
            {
                case ValidationException validationCase:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = validationCase.Message;
                    errors= validationCase.Errors;
                    break;
                case ConflictException conflictException:
                        statusCode= StatusCodes.Status409Conflict;
                    message= conflictException.Message;
                    break;
                case UnauthorizedException unauthorizedException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    message= unauthorizedException.Message;
                    break;
                case ForbiddenException forbiddenException:
                    statusCode = StatusCodes.Status403Forbidden;
                    message= forbiddenException.Message;
                    break;
                case NotFoundException notFoundException:
                    statusCode= StatusCodes.Status404NotFound;
                    message= notFoundException.Message;
                    break;
                case HttpRequestException httpRequestException:
                    statusCode= StatusCodes.Status502BadGateway;
                    message= "Error de conexion con un servicio externo.";
                    break;
                default:
                    statusCode=StatusCodes.Status500InternalServerError;
                    message= "Ocurrió un error inesperado";
                    break;
            }
            if (statusCode >=500)
            {
                _logger.LogError(exception, "Unhandled server error. Method: {Method}, Path: {Path}, StatusCode: {StatusCode}, TraceId: {TraceId}",
                    context.Request.Method,context.Request.Path,statusCode,context.TraceIdentifier);
            }
            else if (statusCode==401 || statusCode==403)
            {
                _logger.LogWarning("Access denied. Method: {Method}, Path: {Path}, StatusCode: {StatusCode}, TraceId: {TraceId}", context.Request.Method, context.Request.Path, statusCode, context.TraceIdentifier);
            }
            context.Response.ContentType="application/json";
            context.Response.StatusCode = statusCode;
            var response = new ErrorResponse
            {
                StatusCode= statusCode,
                Message= message,
                Errors = errors,
                Details = _environment.IsDevelopment() ? exception.StackTrace : null,
                TraceId = context.TraceIdentifier
            };
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            await context.Response.WriteAsJsonAsync(response, options);
        }
    }
}

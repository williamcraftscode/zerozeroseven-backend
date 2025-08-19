using System.Text.Json;
using AutoMapper;
using Backend.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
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
            var correlationId = Guid.NewGuid().ToString();

            _logger.LogError(exception,
                "🚨 System Exception | CorrelationId: {CorrelationId} | Path: {Path} | Exception: {ExceptionType} | Message: {Message}",
                correlationId,
                context.Request.Path,
                exception.GetType().Name,
                exception.Message);

            var statusCode = exception switch
            {
                ArgumentNullException or ArgumentException => 400,
                UnauthorizedAccessException => 401,
                SecurityTokenException => 401,
                TimeoutException or TaskCanceledException => 408,
                AutoMapperMappingException => 400,
                FormatException => 400,
                _ => 500
            };

            var result = Result<object>.Error(GetUserMessage(statusCode));

            // Added correlation ID for logging/debugging system errors
            var response = new
            {
                success = result.IsSuccess,
                message = result.Message,
                data = result.Data,
                errors = result.Errors,
                timestamp = result.Timestamp,
                correlationId
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static string GetUserMessage(int statusCode) => statusCode switch
        {
            400 => "Invalid request",
            401 => "Authentication required",
            408 => "Request timeout - please try again",
            _ => "An unexpected error occurred"
        };
    }
}
using PointCommerce.Core.Exceptions;
using System.Net;
using System.Text.Json;

namespace PointCommerce.API.Middleware;

/// <summary>
/// Global exception handling middleware.
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        ErrorResponse response;
        
        switch (exception)
        {
            case OrderNotFoundException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Message = "Order not found",
                    Type = nameof(OrderNotFoundException)
                };
                break;
            case ProductNotFoundException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Message = "Product not found",
                    Type = nameof(ProductNotFoundException)
                };
                break;
            case StockInsufficientException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Insufficient stock",
                    Type = nameof(StockInsufficientException)
                };
                break;
            case InvalidOrderStatusTransitionException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Invalid order status transition",
                    Type = nameof(InvalidOrderStatusTransitionException)
                };
                break;
            case DomainException domainEx:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = domainEx.Message,
                    Type = domainEx.GetType().Name
                };
                break;
            default:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "An error occurred while processing your request",
                    Type = "InternalServerError"
                };
                break;
        }

        context.Response.StatusCode = response.StatusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }

    private record ErrorResponse
    {
        public int StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public string Type { get; init; } = string.Empty;
    }
}


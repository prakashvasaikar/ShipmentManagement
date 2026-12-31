using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShipmentManagement.Domain;

namespace ShipmentManagement.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode = exception switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,

                ShipmentConflictException => StatusCodes.Status409Conflict,

                _ => StatusCodes.Status500InternalServerError
            };

            string title = statusCode switch
            {
                400 => "Validation Error",
                409 => "Shipment Conflict",
                _ => "Internal Server Error"
            };

            if (statusCode == 500)
            {
                _logger.LogError(exception, "An unexpected error occurred.");
            }

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == 500
                    ? "An unexpected error occurred."
                    : exception.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}

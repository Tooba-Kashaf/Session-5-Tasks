using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ParkingManagement.Exceptions;

namespace ParkingManagement.Middleware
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
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                await WriteProblemDetailsAsync(context, ex);
            }
        }

        private static Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
        {
            // Decide the HTTP status code based on which domain exception was thrown.
            var statusCode = exception switch
            {
                SpotNotFoundException        => StatusCodes.Status404NotFound,
                NoAvailableSpotException     => StatusCodes.Status409Conflict,
                ClosedParkingTicketException => StatusCodes.Status409Conflict,
                SpotAlreadyOccupiedException => StatusCodes.Status409Conflict,
                SpotAlreadyFreeException     => StatusCodes.Status409Conflict,
                TicketNotFoundException      => StatusCodes.Status404NotFound,
                InvalidLoginException         => StatusCodes.Status401Unauthorized,
                VehicleAlreadyParkedException => StatusCodes.Status409Conflict,
                _                            => StatusCodes.Status500InternalServerError,
            };

            var problem = new ProblemDetails
            {
                Status   = statusCode,
                Title    = statusCode == StatusCodes.Status500InternalServerError
                               ? "An unexpected error occurred."
                               : exception.Message,
                Type     = $"https://httpstatuses.io/{statusCode}",
                Instance = context.Request.Path,
            };

            context.Response.StatusCode  = statusCode;
            context.Response.ContentType = "application/problem+json";

            var json = JsonSerializer.Serialize(problem);
            return context.Response.WriteAsync(json);
        }
    }
}

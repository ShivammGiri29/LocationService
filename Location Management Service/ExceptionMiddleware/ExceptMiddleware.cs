using Location_Management_Service.Exceptions;
using Location_Management_Service.Helper;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace Location_Management_Service.ExceptionMiddleware
{
    public class ExceptMiddleware
    {
        private readonly ILogger<ExceptMiddleware> _logger;
        private readonly RequestDelegate _next;

        public ExceptMiddleware(
            RequestDelegate next,
            ILogger<ExceptMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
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

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            ApiError apiError;

            var traceId = context.TraceIdentifier;
            var path = context.Request.Path;
            var method = context.Request.Method;

            switch (ex)
            {
                case BadRequestException badRequestEx:
                    statusCode = HttpStatusCode.BadRequest;
                    apiError = new ApiError
                    {
                        Code = "BAD_REQUEST",
                        Details = badRequestEx.Message
                    };

                    _logger.LogWarning(ex,
                        "BadRequest occurred. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                        traceId, method, path);
                    break;

                case NotFoundException notFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    apiError = new ApiError
                    {
                        Code = "NOT_FOUND",
                        Details = notFoundEx.Message
                    };

                    _logger.LogInformation(ex,
                        "NotFound occurred. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                        traceId, method, path);
                    break;

                case DbUpdateException dbUpdateEx:
                    statusCode = HttpStatusCode.BadRequest;
                    apiError = new ApiError
                    {
                        Code = "DATABASE_ERROR",
                        Details = dbUpdateEx.InnerException?.Message ?? dbUpdateEx.Message
                    };

                    _logger.LogError(dbUpdateEx,
                        "Database error. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                        traceId, method, path);
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    apiError = new ApiError
                    {
                        Code = "INTERNAL_SERVER_ERROR",
                        Details = ex.Message
                    };

                    _logger.LogError(ex,
                        "Unhandled server error. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
                        traceId, method, path);
                    break;
            }

            var response = ApiResponse<object>.FailureResponse(
                "Something went wrong",
                apiError);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }


    }
}

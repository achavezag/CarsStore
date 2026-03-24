using System.Net;
using System.Text.Json;
using CS.Application.Exceptions;
using CS.WebAPI.Contracts;

namespace CS.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex);
        }
    }

    private static async Task HandleException(HttpContext context, Exception ex)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        var error = "Internal Server Error";

        if (ex is BusinessException)
        {
            statusCode = HttpStatusCode.BadRequest;
            error = "Business Error";
        }

        var response = new ErrorResponse
        {
            Status = (int)statusCode,
            Error = error,
            Message = ex.Message,
            TraceId = context.TraceIdentifier
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}
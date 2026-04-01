using System.Net;
using System.Text.Json;
using ContactManager.Application.Common.Exceptions;
using ContactManager.Application.Common.Models;
using ContactManager.Domain.Exceptions;

namespace ContactManager.WebApi.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        var (statusCode, result) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                Result<object>.Failure(
                    validationEx.Errors.SelectMany(e => e.Value))),

            NotFoundException => (
                HttpStatusCode.NotFound,
                Result<object>.Failure(exception.Message)),

            DomainException => (
                HttpStatusCode.BadRequest,
                Result<object>.Failure(exception.Message)),

            _ => LogAndCreateInternalError(exception)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private (HttpStatusCode, Result<object>) LogAndCreateInternalError(Exception exception)
    {
        _logger.LogError(exception, "Erro inesperado");
        return (HttpStatusCode.InternalServerError,
            Result<object>.Failure("Ocorreu um erro interno no servidor."));
    }
}

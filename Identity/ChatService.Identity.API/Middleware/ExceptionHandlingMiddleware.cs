using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace ChatService.Identity.API.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var traceId = context.TraceIdentifier;

            _logger.LogError(ex, "Unhandled exception. traceId={TraceId} path={Path}", traceId, context.Request.Path);

            var (statusCode, title) = ex switch
            {
                ArgumentException => ((int)HttpStatusCode.BadRequest, "Bad request"),
                InvalidOperationException => ((int)HttpStatusCode.BadRequest, "Bad request"),
                UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, "Unauthorized"),
                KeyNotFoundException => ((int)HttpStatusCode.NotFound, "Not found"),
                _ => ((int)HttpStatusCode.InternalServerError, "Internal server error")
            };

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = _env.IsDevelopment() ? ex.Message : null,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = traceId;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}


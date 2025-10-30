using Microsoft.AspNetCore.Http;
using BancoFamiliar.Commons.Helpers.Errors; // <- donde están ApiError y ApiErrorFactory

namespace BancoFamiliar.Commons.Helpers.Http;

public static class HelperErrorResponse
{
    public static IResult FromError(HttpContext ctx, ApiError e)
        => Results.Problem(
            title: e.Message,
            statusCode: e.Status,
            instance: ctx.Request.Path,
            extensions: new Dictionary<string, object?>
            {
                ["code"]    = e.Code,
                ["traceId"] = e.TraceId ?? ctx.TraceIdentifier,
                ["errors"]  = e.Errors!
            });

    public static IResult BadRequest(HttpContext ctx, string message, object? errors = null)
        => FromError(ctx, ApiErrorFactory.BadRequest(message, errors));

    public static IResult Unauthorized(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.Unauthorized(message));

    public static IResult Forbidden(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.Forbidden(message));

    public static IResult NotFound(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.NotFound(message));

    public static IResult Conflict(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.Conflict(message));

    public static IResult Unprocessable(HttpContext ctx, string message, object? errors = null)
        => FromError(ctx, ApiErrorFactory.Unprocessable(message, errors));

    public static IResult TooManyRequests(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.TooManyRequests(message));

    public static IResult ServerError(HttpContext ctx, string message)
        => FromError(ctx, ApiErrorFactory.ServerError(message));
}
using Microsoft.AspNetCore.Http;

namespace BancoFamiliar.Commons.Helpers.Errors;

public static class ApiErrorFactory
{
    public static ApiError BadRequest(string message, object? errors = null) => New(StatusCodes.Status400BadRequest, "bad_request", message, errors);
    public static ApiError Unauthorized(string message)                     => New(StatusCodes.Status401Unauthorized, "unauthorized", message);
    public static ApiError Forbidden(string message)                        => New(StatusCodes.Status403Forbidden, "forbidden", message);
    public static ApiError NotFound(string message)                         => New(StatusCodes.Status404NotFound, "not_found", message);
    public static ApiError Conflict(string message)                         => New(StatusCodes.Status409Conflict, "conflict", message);
    public static ApiError Unprocessable(string message, object? errors=null)=> New(StatusCodes.Status422UnprocessableEntity, "unprocessable", message, errors);
    public static ApiError TooManyRequests(string message)                  => New(StatusCodes.Status429TooManyRequests, "too_many_requests", message);
    public static ApiError ServerError(string message)                      => New(StatusCodes.Status500InternalServerError, "server_error", message);

    private static ApiError New(int status, string code, string message, object? errors = null) =>
        new ApiError { Status = status, Code = code, Message = message, Errors = errors };
}
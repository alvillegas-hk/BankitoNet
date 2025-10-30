namespace BancoFamiliar.Commons.Helpers.Errors;

public sealed class ApiError
{
    public int Status { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? Code { get; init; }
    public string? TraceId { get; init; }
    public object? Errors { get; init; }
}
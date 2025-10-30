namespace BancoFamiliar.Commons.Helpers.Errors;

public sealed class AppException : Exception
{
    public int Status { get; }
    public string Code { get; }
    public object? Extra { get; }

    public AppException(int status, string code, string message, object? extra = null)
        : base(message)
    { Status = status; Code = code; Extra = extra; }
}
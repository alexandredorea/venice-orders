namespace VeniceOrders.Application.Common;

public class ApiResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<ErrorDetail> Error { get; set; } = new();

    public static ApiResult<T> SuccessResult(T data, string message = "Operação realizada com sucesso")
    {
        return new ApiResult<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Error = new List<ErrorDetail>()
        };
    }

    public static ApiResult<T> FailureResult(string message, List<ErrorDetail>? errors = null)
    {
        return new ApiResult<T>
        {
            Success = false,
            Message = message,
            Data = default,
            Error = errors ?? new List<ErrorDetail>()
        };
    }
}

public class ErrorDetail
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
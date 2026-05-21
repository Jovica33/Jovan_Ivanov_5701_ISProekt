namespace ComputerStore.Application.Common;

public class ServiceResult<T>
{
    private ServiceResult(bool isSuccess, T? value, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        StatusCode = statusCode;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public string? Error { get; }

    public int StatusCode { get; }

    public static ServiceResult<T> Ok(T value)
    {
        return new ServiceResult<T>(true, value, null, 200);
    }

    public static ServiceResult<T> Fail(string error, int statusCode = 400)
    {
        return new ServiceResult<T>(false, default, error, statusCode);
    }
}

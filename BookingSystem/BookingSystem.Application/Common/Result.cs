

namespace BookingSystem.Application.Common;

public class Result
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public static Result Success()
    {
        return new Result { IsSuccess = true };
    }
    public static Result Failure(string error)
    {
        return new Result { IsSuccess = false, Error = error };
    }   
}

public class Result<T> : Result
{
    public T? Value { get; set; }

    public static Result<T> Success(T value)
    {
        return new Result<T> { IsSuccess = true, Value = value };
    }

    public new static Result<T> Failure(string error)
    {
        return new Result<T> { IsSuccess = false, Error = error };
    }
}
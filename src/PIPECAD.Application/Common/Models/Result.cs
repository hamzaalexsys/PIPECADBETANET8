namespace PIPECAD.Application.Common.Models;

/// <summary>
/// Generic result wrapper for operation outcomes
/// </summary>
public class Result
{
    internal Result(bool succeeded, IEnumerable<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
    }

    public bool Succeeded { get; }
    public string[] Errors { get; }

    public static Result Success()
    {
        return new Result(true, Array.Empty<string>());
    }

    public static Result Failure(IEnumerable<string> errors)
    {
        return new Result(false, errors);
    }

    public static Result Failure(string error)
    {
        return new Result(false, new[] { error });
    }
}

/// <summary>
/// Generic result wrapper with data
/// </summary>
/// <typeparam name="T">Data type</typeparam>
public class Result<T>
{
    internal Result(bool succeeded, T? data, IEnumerable<string> errors)
    {
        Succeeded = succeeded;
        Data = data;
        Errors = errors.ToArray();
    }

    public bool Succeeded { get; }
    public T? Data { get; }
    public string[] Errors { get; }

    public static Result<T> Success(T data)
    {
        return new Result<T>(true, data, Array.Empty<string>());
    }

    public static Result<T> Failure(IEnumerable<string> errors)
    {
        return new Result<T>(false, default, errors);
    }

    public static Result<T> Failure(string error)
    {
        return new Result<T>(false, default, new[] { error });
    }
}

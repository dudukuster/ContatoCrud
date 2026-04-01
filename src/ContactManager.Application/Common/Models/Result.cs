namespace ContactManager.Application.Common.Models;

public class Result<T>
{
    internal Result(bool succeeded, IEnumerable<string> errors, T? data, string statusMessage)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
        Data = data;
        StatusMessage = statusMessage;
    }

    internal Result() { }

    public bool Succeeded { get; set; }
    public string[] Errors { get; set; } = [];
    public T? Data { get; set; }
    public string? StatusMessage { get; set; }

    public static Result<T> Success(T data, string statusMessage = "")
    {
        return new Result<T>(true, [], data, statusMessage);
    }

    public static Result<T> Failure(string error)
    {
        return new Result<T>(false, [error], default, "");
    }

    public static Result<T> Failure(IEnumerable<string> errors)
    {
        return new Result<T>(false, errors, default, "");
    }
}

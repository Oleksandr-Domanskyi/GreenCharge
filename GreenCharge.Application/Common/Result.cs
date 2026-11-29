namespace GreenCharge.Application.Common;

public class Result : IFailureResult<Result>
{
    protected Result(IReadOnlyList<Error> errors)
    {
        Errors = errors;
    }

    public bool Success => Errors.Count == 0;
    public IReadOnlyList<Error> Errors { get; }

    public static Result Ok() => new([]);
    public static Result Fail(Error error, params Error[] moreErrors) => new([error, .. moreErrors]);
    public static Result FromErrors(IReadOnlyList<Error> errors) => new(errors);

    public static implicit operator Result(Error error) => Fail(error);
}

public class Result<T> : Result, IFailureResult<Result<T>>
{
    private Result(T? data, IReadOnlyList<Error> errors) : base(errors)
    {
        Data = data;
    }

    public T? Data { get; }

    public static Result<T> Ok(T data) => new(data, []);
    public static new Result<T> Fail(Error error, params Error[] moreErrors) => new(default, [error, .. moreErrors]);
    public static new Result<T> FromErrors(IReadOnlyList<Error> errors) => new(default, errors);

    public static implicit operator Result<T>(T data) => Ok(data);
    public static implicit operator Result<T>(Error error) => Fail(error);
}

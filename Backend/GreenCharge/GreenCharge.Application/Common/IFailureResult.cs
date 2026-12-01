namespace GreenCharge.Application.Common;

// Lets generic code (the validation pipeline) build a failed result of any Result type.
public interface IFailureResult<TSelf> where TSelf : IFailureResult<TSelf>
{
    static abstract TSelf FromErrors(IReadOnlyList<Error> errors);
}

using System.Text.Json.Serialization;

namespace GreenCharge.Application.Common;

public record Error(string Code, string Message, [property: JsonIgnore] ErrorType Type)
{
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
    public static Error Unavailable(string code, string message) => new(code, message, ErrorType.Unavailable);
    public static Error Unexpected(string message) => new("Server.Unexpected", message, ErrorType.Unexpected);
}

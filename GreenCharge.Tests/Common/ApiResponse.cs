namespace GreenCharge.Tests.Common;

// Shape of the API's Result JSON, used to read responses in tests.
public record ApiResponse<T>(T? Data, List<ApiError> Errors);

public record ApiError(string Code, string Message);

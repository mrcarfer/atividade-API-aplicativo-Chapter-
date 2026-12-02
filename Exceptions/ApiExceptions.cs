namespace ChapterApi.Exceptions;

public abstract class ApiException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public sealed class BadRequestApiException(string message) : ApiException(message, 400);

public sealed class UnauthorizedApiException(string message) : ApiException(message, 401);

public sealed class NotFoundException(string message) : ApiException(message, 404);

public sealed class ConflictException(string message) : ApiException(message, 409);

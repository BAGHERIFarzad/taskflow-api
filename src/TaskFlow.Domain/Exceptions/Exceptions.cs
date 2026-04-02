namespace TaskFlow.Domain.Exceptions;

public sealed class DomainException(string message) : Exception(message);

public sealed class NotFoundException(string name, object key)
    : Exception($"Entity '{name}' with key '{key}' was not found.");

public sealed class UnauthorizedException(string message = "Unauthorized access.")
    : Exception(message);

namespace Core.Exceptions;

public sealed class DomainException(string message) : InvalidOperationException(message);
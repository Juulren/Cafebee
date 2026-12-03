namespace Cafebee.Api.Exceptions;

/// <summary>Mapped to HTTP 404 by the error handling middleware.</summary>
public class NotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' was not found.");

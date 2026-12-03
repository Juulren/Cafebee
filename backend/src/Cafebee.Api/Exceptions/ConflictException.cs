namespace Cafebee.Api.Exceptions;

/// <summary>
/// The request clashes with the current state of the data (for example a duplicate name).
/// Mapped to HTTP 409 by the error handling middleware.
/// </summary>
public class ConflictException(string message) : Exception(message);

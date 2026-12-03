namespace Cafebee.Api.Exceptions;

/// <summary>
/// Thrown when a request breaks a rule of the café (for example ordering an item that is sold out).
/// Mapped to HTTP 400 by the error handling middleware.
/// </summary>
public class BusinessRuleException(string message) : Exception(message);

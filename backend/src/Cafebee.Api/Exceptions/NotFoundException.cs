using Cafebee.Api.Localization;
namespace Cafebee.Api.Exceptions;

/// <summary>Mapped to HTTP 404 by the error handling middleware.</summary>
public class NotFoundException(string resource, object key)
    : Exception(Messages.Get("{0} '{1}' was not found.", Messages.Get(resource), key));

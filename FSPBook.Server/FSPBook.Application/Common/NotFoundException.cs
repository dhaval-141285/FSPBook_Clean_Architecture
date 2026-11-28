namespace FSPBook.Application.Common;

/// <summary>Raised when a requested resource does not exist.</summary>
public class NotFoundException(string resource, object key)
    : Exception($"{resource} with id '{key}' was not found.");

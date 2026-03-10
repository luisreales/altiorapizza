namespace AltioraPizza.Domain.Exceptions;

// Use this when a request tries to modify a non-existent entity
public class EntityNotFoundException(string name, object key)
    : DomainException($"{name} with id ({key}) was not found.");

// Use this for business rule violations (e.g., cancelling a pizza already in the oven)
public class InvalidOrderStateException(string message) : DomainException(message);

// Use this for security or profile issues
public class CustomerBlockedException(string email)
    : DomainException($"Customer {email} is currently inactive and cannot place orders.");
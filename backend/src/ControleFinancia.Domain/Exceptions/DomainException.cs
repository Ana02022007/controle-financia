namespace ControleFinancia.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma invariante ou regra de negócio do domínio é violada.
/// </summary>
public class DomainException(string message) : Exception(message);


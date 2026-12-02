using Microsoft.Extensions.DependencyInjection;

namespace ControleFinancia.Application;

/// <summary>
/// Registro de dependências da camada de aplicação.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}


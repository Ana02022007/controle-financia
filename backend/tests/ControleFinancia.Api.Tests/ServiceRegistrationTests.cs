using ControleFinancia.Application;
using ControleFinancia.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ControleFinancia.Api.Tests;

public class ServiceRegistrationTests
{
    [Fact]
    public void AddInfrastructure_ShouldThrowWhenConnectionStringMissing()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            services.AddInfrastructure(configuration));

        Assert.Contains("DefaultConnection", exception.Message);
    }

    [Fact]
    public void AddApplicationAndInfrastructure_ShouldRegisterDbContextWhenConfigured()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=(localdb)\\mssqllocaldb;Database=ControleFinanciaTest;Trusted_Connection=True;"
            })
            .Build();

        services.AddApplication();
        services.AddInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();
        var dbContext = provider.GetService<ControleFinancia.Infrastructure.Persistence.AppDbContext>();

        Assert.NotNull(dbContext);
    }
}


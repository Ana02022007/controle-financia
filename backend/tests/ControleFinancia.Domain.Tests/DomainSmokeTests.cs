using ControleFinancia.Domain.Common;
using ControleFinancia.Domain.Exceptions;

namespace ControleFinancia.Domain.Tests;

public class DomainSmokeTests
{
    private sealed class SampleEntity : BaseEntity
    {
        public void Touch() => MarkUpdated();
    }

    [Fact]
    public void BaseEntity_ShouldInitializeIdAndCreatedAtUtc()
    {
        var entity = new SampleEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal(TimeSpan.Zero, entity.CreatedAt.Offset);
        Assert.Null(entity.UpdatedAt);

        entity.Touch();

        Assert.NotNull(entity.UpdatedAt);
    }

    [Fact]
    public void DomainException_ShouldPreserveMessage()
    {
        var exception = new DomainException("Regra de negócio violada.");

        Assert.Equal("Regra de negócio violada.", exception.Message);
    }
}


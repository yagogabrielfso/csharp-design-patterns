using DesignPatterns.Structural.Decorator;

namespace DesignPatterns.Tests.Structural;

public class DecoratorTests
{
    private static InMemoryProductRepository CreateRepository() =>
        new([new Product(1, "Teclado", 250m), new Product(2, "Mouse", 120m)]);

    [Fact]
    public void Cache_avoids_repeated_calls_within_ttl()
    {
        var inner = CreateRepository();
        var clock = new ManualTimeProvider(DateTimeOffset.Parse("2026-01-01T10:00:00Z"));
        IProductRepository repository = new CachedProductRepository(inner, TimeSpan.FromMinutes(5), clock);

        repository.GetById(1);
        repository.GetById(1);
        clock.Advance(TimeSpan.FromMinutes(4));
        var product = repository.GetById(1);

        Assert.Equal("Teclado", product?.Name);
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public void Cache_reloads_after_ttl_expires()
    {
        var inner = CreateRepository();
        var clock = new ManualTimeProvider(DateTimeOffset.Parse("2026-01-01T10:00:00Z"));
        var repository = new CachedProductRepository(inner, TimeSpan.FromMinutes(5), clock);

        repository.GetById(1);
        clock.Advance(TimeSpan.FromMinutes(6));
        repository.GetById(1);

        Assert.Equal(2, inner.Calls);
    }

    [Fact]
    public void Decorators_can_be_stacked()
    {
        var inner = CreateRepository();
        var logs = new List<string>();
        IProductRepository repository = new LoggingProductRepository(
            new CachedProductRepository(inner, TimeSpan.FromMinutes(5)),
            logs.Add);

        repository.GetById(2);
        repository.GetById(2);
        repository.GetById(99);

        Assert.Equal(2, inner.Calls);
        Assert.Equal(6, logs.Count);
        Assert.Contains("Produto 99 não encontrado", logs);
    }

    private sealed class ManualTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _now = start;

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan by) => _now = _now.Add(by);
    }
}

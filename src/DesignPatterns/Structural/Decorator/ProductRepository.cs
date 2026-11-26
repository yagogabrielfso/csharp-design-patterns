namespace DesignPatterns.Structural.Decorator;

public sealed record Product(int Id, string Name, decimal Price);

public interface IProductRepository
{
    Product? GetById(int id);
}

/// <summary>Implementação concreta. Em um sistema real, consultaria o banco.</summary>
public sealed class InMemoryProductRepository(IEnumerable<Product> products) : IProductRepository
{
    private readonly Dictionary<int, Product> _products = products.ToDictionary(product => product.Id);

    public int Calls { get; private set; }

    public Product? GetById(int id)
    {
        Calls++;
        return _products.GetValueOrDefault(id);
    }
}

/// <summary>
/// Decorator de cache: tem a mesma interface do repositório, guarda o resultado
/// por um tempo e só chama o repositório decorado quando o item expira.
/// </summary>
public sealed class CachedProductRepository(IProductRepository inner, TimeSpan ttl, TimeProvider timeProvider) : IProductRepository
{
    private readonly Dictionary<int, (Product? Product, DateTimeOffset ExpiresAt)> _cache = new();

    public CachedProductRepository(IProductRepository inner, TimeSpan ttl)
        : this(inner, ttl, TimeProvider.System)
    {
    }

    public Product? GetById(int id)
    {
        var now = timeProvider.GetUtcNow();

        if (_cache.TryGetValue(id, out var entry) && entry.ExpiresAt > now)
            return entry.Product;

        var product = inner.GetById(id);
        _cache[id] = (product, now.Add(ttl));
        return product;
    }
}

/// <summary>Decorator de log: pode ser empilhado com o de cache sem que um conheça o outro.</summary>
public sealed class LoggingProductRepository(IProductRepository inner, Action<string> log) : IProductRepository
{
    public Product? GetById(int id)
    {
        log($"Buscando produto {id}");
        var product = inner.GetById(id);
        log(product is null ? $"Produto {id} não encontrado" : $"Produto {id} encontrado");
        return product;
    }
}

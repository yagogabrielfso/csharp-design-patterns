namespace DesignPatterns.Behavioral.Observer;

public sealed record OrderPlaced(Guid OrderId, string CustomerEmail, IReadOnlyDictionary<string, int> Items);

public interface IOrderObserver
{
    void OnOrderPlaced(OrderPlaced order);
}

/// <summary>
/// Subject. Avisa todos os interessados quando um pedido é feito,
/// sem conhecer o que cada um faz com o aviso.
/// </summary>
public sealed class OrderPublisher
{
    private readonly List<IOrderObserver> _observers = [];

    public IDisposable Subscribe(IOrderObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);

        return new Subscription(() => _observers.Remove(observer));
    }

    public void Publish(OrderPlaced order)
    {
        foreach (var observer in _observers.ToArray())
            observer.OnOrderPlaced(order);
    }

    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        private Action? _unsubscribe = unsubscribe;

        public void Dispose()
        {
            _unsubscribe?.Invoke();
            _unsubscribe = null;
        }
    }
}

public sealed class EmailNotifier : IOrderObserver
{
    private readonly List<string> _sent = [];

    public IReadOnlyList<string> Sent => _sent;

    public void OnOrderPlaced(OrderPlaced order) =>
        _sent.Add($"Para {order.CustomerEmail}: pedido {order.OrderId} recebido.");
}

public sealed class StockUpdater(Dictionary<string, int> stock) : IOrderObserver
{
    public void OnOrderPlaced(OrderPlaced order)
    {
        foreach (var (sku, quantity) in order.Items)
            stock[sku] = stock.GetValueOrDefault(sku) - quantity;
    }
}

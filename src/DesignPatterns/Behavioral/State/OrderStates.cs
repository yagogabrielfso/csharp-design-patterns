namespace DesignPatterns.Behavioral.State;

public enum OrderStatus
{
    Pending,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}

/// <summary>
/// Cada estado sabe quais transições são permitidas a partir dele.
/// Por padrão, toda ação é proibida; o estado libera só o que faz sentido.
/// </summary>
public abstract class OrderState
{
    public abstract OrderStatus Status { get; }

    public virtual OrderState Pay() => throw Invalid(nameof(Pay));
    public virtual OrderState Ship() => throw Invalid(nameof(Ship));
    public virtual OrderState Deliver() => throw Invalid(nameof(Deliver));
    public virtual OrderState Cancel() => throw Invalid(nameof(Cancel));

    private InvalidOperationException Invalid(string action) =>
        new($"Não é possível executar '{action}' com o pedido em '{Status}'.");
}

public sealed class PendingState : OrderState
{
    public override OrderStatus Status => OrderStatus.Pending;
    public override OrderState Pay() => new PaidState();
    public override OrderState Cancel() => new CancelledState();
}

public sealed class PaidState : OrderState
{
    public override OrderStatus Status => OrderStatus.Paid;
    public override OrderState Ship() => new ShippedState();
    public override OrderState Cancel() => new CancelledState();
}

public sealed class ShippedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Shipped;
    public override OrderState Deliver() => new DeliveredState();
}

public sealed class DeliveredState : OrderState
{
    public override OrderStatus Status => OrderStatus.Delivered;
}

public sealed class CancelledState : OrderState
{
    public override OrderStatus Status => OrderStatus.Cancelled;
}

/// <summary>
/// Contexto. Delega as ações ao estado atual em vez de espalhar
/// if/switch de status pelos métodos.
/// </summary>
public sealed class Order
{
    private readonly List<OrderStatus> _history = [OrderStatus.Pending];
    private OrderState _state = new PendingState();

    public OrderStatus Status => _state.Status;
    public IReadOnlyList<OrderStatus> History => _history;

    public void Pay() => Transition(_state.Pay());
    public void Ship() => Transition(_state.Ship());
    public void Deliver() => Transition(_state.Deliver());
    public void Cancel() => Transition(_state.Cancel());

    private void Transition(OrderState next)
    {
        _state = next;
        _history.Add(next.Status);
    }
}

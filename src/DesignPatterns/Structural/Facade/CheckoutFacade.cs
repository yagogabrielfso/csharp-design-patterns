namespace DesignPatterns.Structural.Facade;

public sealed record CartItem(string Sku, int Quantity, decimal UnitPrice);

public sealed record CheckoutResult(bool Success, string Message, decimal Total = 0m, string? TrackingCode = null);

public sealed class InventoryService(Dictionary<string, int> stock)
{
    public bool IsAvailable(IEnumerable<CartItem> items) =>
        items.All(item => stock.GetValueOrDefault(item.Sku) >= item.Quantity);

    public void Reserve(IEnumerable<CartItem> items)
    {
        foreach (var item in items)
            stock[item.Sku] -= item.Quantity;
    }

    public int StockOf(string sku) => stock.GetValueOrDefault(sku);
}

public sealed class PaymentGateway(decimal availableBalance)
{
    public bool Charge(decimal amount)
    {
        if (amount > availableBalance)
            return false;

        availableBalance -= amount;
        return true;
    }
}

public sealed class ShippingService
{
    private int _sequence;

    public decimal Calculate(decimal subtotal) => subtotal >= 200m ? 0m : 19.90m;

    public string Schedule(string customerId) => $"BR{++_sequence:D6}-{customerId}";
}

public sealed class NotificationService
{
    private readonly List<string> _sent = [];

    public IReadOnlyList<string> Sent => _sent;

    public void Send(string customerId, string message) => _sent.Add($"{customerId}: {message}");
}

/// <summary>
/// Facade: expõe uma única operação de checkout e esconde a ordem
/// e as regras de uso dos quatro subsistemas.
/// </summary>
public sealed class CheckoutFacade(
    InventoryService inventory,
    PaymentGateway payment,
    ShippingService shipping,
    NotificationService notification)
{
    public CheckoutResult PlaceOrder(string customerId, IReadOnlyList<CartItem> items)
    {
        if (items.Count == 0)
            return new CheckoutResult(false, "Carrinho vazio.");

        if (!inventory.IsAvailable(items))
            return new CheckoutResult(false, "Produto sem estoque.");

        var subtotal = items.Sum(item => item.Quantity * item.UnitPrice);
        var total = subtotal + shipping.Calculate(subtotal);

        if (!payment.Charge(total))
            return new CheckoutResult(false, "Pagamento recusado.");

        inventory.Reserve(items);
        var trackingCode = shipping.Schedule(customerId);
        notification.Send(customerId, $"Pedido confirmado. Rastreio: {trackingCode}");

        return new CheckoutResult(true, "Pedido confirmado.", total, trackingCode);
    }
}

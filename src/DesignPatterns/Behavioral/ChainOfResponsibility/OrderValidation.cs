namespace DesignPatterns.Behavioral.ChainOfResponsibility;

public sealed record OrderLine(string Sku, int Quantity);

public sealed record OrderRequest(string CustomerId, IReadOnlyList<OrderLine> Lines);

public sealed record ValidationResult(bool IsValid, string? Error = null)
{
    public static ValidationResult Ok() => new(true);

    public static ValidationResult Fail(string error) => new(false, error);
}

/// <summary>
/// Cada validação é um elo da corrente. Se passar, entrega para o próximo;
/// se falhar, interrompe a corrente e devolve o erro.
/// </summary>
public abstract class OrderValidator
{
    private OrderValidator? _next;

    public OrderValidator SetNext(OrderValidator next)
    {
        _next = next;
        return next;
    }

    public ValidationResult Validate(OrderRequest order)
    {
        var result = Check(order);
        if (!result.IsValid || _next is null)
            return result;

        return _next.Validate(order);
    }

    protected abstract ValidationResult Check(OrderRequest order);
}

public sealed class NotEmptyValidator : OrderValidator
{
    protected override ValidationResult Check(OrderRequest order) =>
        order.Lines.Count > 0 && order.Lines.All(line => line.Quantity > 0)
            ? ValidationResult.Ok()
            : ValidationResult.Fail("O pedido não tem itens válidos.");
}

public sealed class BlockedCustomerValidator(ISet<string> blockedCustomers) : OrderValidator
{
    protected override ValidationResult Check(OrderRequest order) =>
        blockedCustomers.Contains(order.CustomerId)
            ? ValidationResult.Fail($"Cliente {order.CustomerId} bloqueado.")
            : ValidationResult.Ok();
}

public sealed class StockValidator(IReadOnlyDictionary<string, int> stock) : OrderValidator
{
    protected override ValidationResult Check(OrderRequest order)
    {
        var missing = order.Lines.FirstOrDefault(line => stock.GetValueOrDefault(line.Sku) < line.Quantity);

        return missing is null
            ? ValidationResult.Ok()
            : ValidationResult.Fail($"Estoque insuficiente para {missing.Sku}.");
    }
}

public sealed class MaxItemsValidator(int maxItems) : OrderValidator
{
    protected override ValidationResult Check(OrderRequest order) =>
        order.Lines.Sum(line => line.Quantity) <= maxItems
            ? ValidationResult.Ok()
            : ValidationResult.Fail($"O pedido passa do limite de {maxItems} itens.");
}

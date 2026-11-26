namespace DesignPatterns.Behavioral.Strategy;

/// <summary>Cada regra de desconto vira uma estratégia intercambiável.</summary>
public interface IDiscountStrategy
{
    decimal Calculate(decimal subtotal);
}

public sealed class NoDiscount : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) => 0m;
}

public sealed class PercentageDiscount : IDiscountStrategy
{
    private readonly decimal _percentage;

    public PercentageDiscount(decimal percentage)
    {
        if (percentage is <= 0m or > 100m)
            throw new ArgumentOutOfRangeException(nameof(percentage), "O percentual deve estar entre 0 e 100.");

        _percentage = percentage;
    }

    public decimal Calculate(decimal subtotal) => Math.Round(subtotal * _percentage / 100m, 2);
}

public sealed class FixedAmountDiscount(decimal amount) : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) => Math.Min(amount, subtotal);
}

public sealed class MinimumPurchaseDiscount(decimal minimumSubtotal, IDiscountStrategy discount) : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) =>
        subtotal >= minimumSubtotal ? discount.Calculate(subtotal) : 0m;
}

/// <summary>
/// Contexto. Escolhe a estratégia pelo cupom, sem um switch que precise ser
/// alterado a cada nova promoção: basta registrar outra estratégia.
/// </summary>
public sealed class PriceCalculator(IReadOnlyDictionary<string, IDiscountStrategy> coupons)
{
    private static readonly IDiscountStrategy Default = new NoDiscount();

    public decimal CalculateTotal(decimal subtotal, string? couponCode = null)
    {
        var strategy = couponCode is not null && coupons.TryGetValue(couponCode, out var found)
            ? found
            : Default;

        return subtotal - strategy.Calculate(subtotal);
    }
}

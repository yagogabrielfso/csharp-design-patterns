using DesignPatterns.Behavioral.Strategy;

namespace DesignPatterns.Tests.Behavioral;

public class StrategyTests
{
    private readonly PriceCalculator _calculator = new(new Dictionary<string, IDiscountStrategy>
    {
        ["DEZOFF"] = new PercentageDiscount(10m),
        ["MENOS50"] = new FixedAmountDiscount(50m),
        ["ACIMA300"] = new MinimumPurchaseDiscount(300m, new PercentageDiscount(15m))
    });

    [Theory]
    [InlineData(null, 200, 200)]
    [InlineData("INEXISTENTE", 200, 200)]
    [InlineData("DEZOFF", 200, 180)]
    [InlineData("MENOS50", 200, 150)]
    [InlineData("MENOS50", 30, 0)]
    [InlineData("ACIMA300", 200, 200)]
    [InlineData("ACIMA300", 400, 340)]
    public void Applies_strategy_selected_by_coupon(string? coupon, int subtotal, int expected)
    {
        Assert.Equal((decimal)expected, _calculator.CalculateTotal(subtotal, coupon));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Invalid_percentage_is_rejected(int percentage)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PercentageDiscount(percentage));
    }
}

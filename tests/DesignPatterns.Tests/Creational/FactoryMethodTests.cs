using DesignPatterns.Creational.FactoryMethod;

namespace DesignPatterns.Tests.Creational;

public class FactoryMethodTests
{
    [Fact]
    public void Pix_is_approved_without_fee()
    {
        var result = new PixPaymentService().Pay(100m);

        Assert.True(result.Approved);
        Assert.Equal("Pix", result.Method);
        Assert.Equal(0m, result.Fee);
    }

    [Fact]
    public void Credit_card_charges_fee_and_respects_limit()
    {
        var approved = new CreditCardPaymentService(creditLimit: 1_000m).Pay(100m);
        var refused = new CreditCardPaymentService(creditLimit: 50m).Pay(100m);

        Assert.True(approved.Approved);
        Assert.Equal(3.50m, approved.Fee);
        Assert.False(refused.Approved);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Invalid_amount_throws(int amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PixPaymentService().Pay(amount));
    }
}

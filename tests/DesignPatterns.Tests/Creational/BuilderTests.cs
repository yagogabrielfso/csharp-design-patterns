using DesignPatterns.Creational.Builder;

namespace DesignPatterns.Tests.Creational;

public class BuilderTests
{
    [Fact]
    public void Builds_complete_order()
    {
        var order = new OrderBuilder()
            .ForCustomer("cliente-1")
            .AddItem("CAMISETA", 2, 59.90m)
            .AddItem("BONE", 1, 39.90m)
            .ShipTo("Rua A, 100", "São Paulo", "01000-000")
            .WithCoupon("BEMVINDO10")
            .Build();

        Assert.Equal("cliente-1", order.CustomerId);
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(159.70m, order.Subtotal);
        Assert.Equal("BEMVINDO10", order.CouponCode);
        Assert.Null(order.Notes);
    }

    [Fact]
    public void Order_without_items_is_not_built()
    {
        var builder = new OrderBuilder()
            .ForCustomer("cliente-1")
            .ShipTo("Rua A, 100", "São Paulo", "01000-000");

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Order_without_address_is_not_built()
    {
        var builder = new OrderBuilder()
            .ForCustomer("cliente-1")
            .AddItem("CAMISETA", 1, 59.90m);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Invalid_quantity_is_rejected_immediately()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderBuilder().AddItem("CAMISETA", 0, 59.90m));
    }
}

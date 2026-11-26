using DesignPatterns.Behavioral.State;

namespace DesignPatterns.Tests.Behavioral;

public class StateTests
{
    [Fact]
    public void Follows_happy_path()
    {
        var order = new Order();

        order.Pay();
        order.Ship();
        order.Deliver();

        Assert.Equal(OrderStatus.Delivered, order.Status);
        OrderStatus[] expected = [OrderStatus.Pending, OrderStatus.Paid, OrderStatus.Shipped, OrderStatus.Delivered];
        Assert.Equal(expected, order.History);
    }

    [Fact]
    public void Paid_order_can_be_cancelled()
    {
        var order = new Order();

        order.Pay();
        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cannot_ship_before_paying()
    {
        var order = new Order();

        var error = Assert.Throws<InvalidOperationException>(order.Ship);

        Assert.Contains("Pending", error.Message);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void Shipped_order_cannot_be_cancelled()
    {
        var order = new Order();
        order.Pay();
        order.Ship();

        Assert.Throws<InvalidOperationException>(order.Cancel);
    }
}

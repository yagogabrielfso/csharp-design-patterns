using DesignPatterns.Structural.Facade;

namespace DesignPatterns.Tests.Structural;

public class FacadeTests
{
    private readonly InventoryService _inventory = new(new Dictionary<string, int> { ["NOTEBOOK"] = 3, ["MOUSE"] = 10 });
    private readonly ShippingService _shipping = new();
    private readonly NotificationService _notification = new();

    private CheckoutFacade CreateFacade(decimal balance) =>
        new(_inventory, new PaymentGateway(balance), _shipping, _notification);

    [Fact]
    public void Successful_checkout_coordinates_all_subsystems()
    {
        var result = CreateFacade(balance: 10_000m).PlaceOrder("cli-7", [new CartItem("NOTEBOOK", 1, 3_500m)]);

        Assert.True(result.Success);
        Assert.Equal(3_500m, result.Total);
        Assert.Equal("BR000001-cli-7", result.TrackingCode);
        Assert.Equal(2, _inventory.StockOf("NOTEBOOK"));
        Assert.Single(_notification.Sent);
    }

    [Fact]
    public void Small_orders_pay_shipping()
    {
        var result = CreateFacade(balance: 1_000m).PlaceOrder("cli-7", [new CartItem("MOUSE", 1, 80m)]);

        Assert.Equal(99.90m, result.Total);
    }

    [Fact]
    public void Refused_payment_keeps_stock_untouched()
    {
        var result = CreateFacade(balance: 100m).PlaceOrder("cli-7", [new CartItem("NOTEBOOK", 1, 3_500m)]);

        Assert.False(result.Success);
        Assert.Equal(3, _inventory.StockOf("NOTEBOOK"));
        Assert.Empty(_notification.Sent);
    }

    [Fact]
    public void Out_of_stock_is_refused()
    {
        var result = CreateFacade(balance: 100_000m).PlaceOrder("cli-7", [new CartItem("NOTEBOOK", 5, 3_500m)]);

        Assert.False(result.Success);
        Assert.Equal("Produto sem estoque.", result.Message);
    }
}

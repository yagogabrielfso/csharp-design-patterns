using DesignPatterns.Behavioral.ChainOfResponsibility;

namespace DesignPatterns.Tests.Behavioral;

public class ChainOfResponsibilityTests
{
    private readonly OrderValidator _chain;

    public ChainOfResponsibilityTests()
    {
        var stock = new Dictionary<string, int> { ["CADEIRA"] = 5, ["MESA"] = 1 };

        _chain = new NotEmptyValidator();
        _chain
            .SetNext(new BlockedCustomerValidator(new HashSet<string> { "cli-bloqueado" }))
            .SetNext(new StockValidator(stock))
            .SetNext(new MaxItemsValidator(maxItems: 4));
    }

    [Fact]
    public void Valid_order_passes_every_link()
    {
        var result = _chain.Validate(new OrderRequest("cli-1", [new OrderLine("CADEIRA", 4)]));

        Assert.True(result.IsValid);
    }

    [Theory]
    [MemberData(nameof(InvalidOrders))]
    public void Chain_stops_at_first_failure(OrderRequest order, string expectedError)
    {
        var result = _chain.Validate(order);

        Assert.False(result.IsValid);
        Assert.Equal(expectedError, result.Error);
    }

    public static TheoryData<OrderRequest, string> InvalidOrders => new()
    {
        { new OrderRequest("cli-1", []), "O pedido não tem itens válidos." },
        { new OrderRequest("cli-bloqueado", [new OrderLine("MESA", 1)]), "Cliente cli-bloqueado bloqueado." },
        { new OrderRequest("cli-1", [new OrderLine("MESA", 2)]), "Estoque insuficiente para MESA." },
        { new OrderRequest("cli-1", [new OrderLine("CADEIRA", 5)]), "O pedido passa do limite de 4 itens." }
    };
}

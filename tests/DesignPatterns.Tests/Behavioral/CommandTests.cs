using DesignPatterns.Behavioral.Command;

namespace DesignPatterns.Tests.Behavioral;

public class CommandTests
{
    private readonly ShoppingCart _cart = new();
    private readonly CartInvoker _invoker = new();

    [Fact]
    public void Undo_reverts_last_command()
    {
        _invoker.Run(new AddItemCommand(_cart, "CAFE", 2));
        _invoker.Run(new AddItemCommand(_cart, "CAFE", 3));

        _invoker.Undo();

        Assert.Equal(2, _cart.QuantityOf("CAFE"));
    }

    [Fact]
    public void Redo_reapplies_undone_command()
    {
        _invoker.Run(new AddItemCommand(_cart, "CAFE", 2));
        _invoker.Undo();
        _invoker.Redo();

        Assert.Equal(2, _cart.QuantityOf("CAFE"));
        Assert.False(_invoker.CanRedo);
    }

    [Fact]
    public void Undo_of_remove_restores_only_what_was_removed()
    {
        _invoker.Run(new AddItemCommand(_cart, "CAFE", 2));
        _invoker.Run(new RemoveItemCommand(_cart, "CAFE", 5));

        Assert.Equal(0, _cart.QuantityOf("CAFE"));

        _invoker.Undo();

        Assert.Equal(2, _cart.QuantityOf("CAFE"));
    }

    [Fact]
    public void New_command_clears_redo_history()
    {
        _invoker.Run(new AddItemCommand(_cart, "CAFE", 1));
        _invoker.Undo();
        _invoker.Run(new AddItemCommand(_cart, "LEITE", 1));

        Assert.False(_invoker.CanRedo);
        Assert.Equal(0, _cart.QuantityOf("CAFE"));
    }
}

namespace DesignPatterns.Behavioral.Command;

public sealed class ShoppingCart
{
    private readonly Dictionary<string, int> _items = new();

    public IReadOnlyDictionary<string, int> Items => _items;

    public void Add(string sku, int quantity) =>
        _items[sku] = _items.GetValueOrDefault(sku) + quantity;

    public void Remove(string sku, int quantity)
    {
        var remaining = _items.GetValueOrDefault(sku) - quantity;
        if (remaining > 0)
            _items[sku] = remaining;
        else
            _items.Remove(sku);
    }

    public int QuantityOf(string sku) => _items.GetValueOrDefault(sku);
}

/// <summary>Uma ação do usuário transformada em objeto, com o caminho de volta.</summary>
public interface ICartCommand
{
    void Execute();
    void Undo();
}

public sealed class AddItemCommand(ShoppingCart cart, string sku, int quantity) : ICartCommand
{
    public void Execute() => cart.Add(sku, quantity);

    public void Undo() => cart.Remove(sku, quantity);
}

public sealed class RemoveItemCommand(ShoppingCart cart, string sku, int quantity) : ICartCommand
{
    private int _removed;

    public void Execute()
    {
        _removed = Math.Min(quantity, cart.QuantityOf(sku));
        cart.Remove(sku, _removed);
    }

    public void Undo() => cart.Add(sku, _removed);
}

/// <summary>Invoker. Executa os comandos e guarda o histórico para desfazer e refazer.</summary>
public sealed class CartInvoker
{
    private readonly Stack<ICartCommand> _undo = new();
    private readonly Stack<ICartCommand> _redo = new();

    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public void Run(ICartCommand command)
    {
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public void Undo()
    {
        if (!CanUndo)
            return;

        var command = _undo.Pop();
        command.Undo();
        _redo.Push(command);
    }

    public void Redo()
    {
        if (!CanRedo)
            return;

        var command = _redo.Pop();
        command.Execute();
        _undo.Push(command);
    }
}

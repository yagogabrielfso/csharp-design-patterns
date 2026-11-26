namespace DesignPatterns.Creational.Builder;

public sealed record OrderItem(string Sku, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}

public sealed record Address(string Street, string City, string ZipCode);

public sealed class Order
{
    internal Order(string customerId, IReadOnlyList<OrderItem> items, Address shippingAddress, string? couponCode, string? notes)
    {
        CustomerId = customerId;
        Items = items;
        ShippingAddress = shippingAddress;
        CouponCode = couponCode;
        Notes = notes;
    }

    public string CustomerId { get; }
    public IReadOnlyList<OrderItem> Items { get; }
    public Address ShippingAddress { get; }
    public string? CouponCode { get; }
    public string? Notes { get; }
    public decimal Subtotal => Items.Sum(item => item.Total);
}

/// <summary>
/// Monta um <see cref="Order"/> passo a passo e só entrega o objeto
/// quando ele está completo e válido.
/// </summary>
public sealed class OrderBuilder
{
    private readonly List<OrderItem> _items = [];
    private string? _customerId;
    private Address? _shippingAddress;
    private string? _couponCode;
    private string? _notes;

    public OrderBuilder ForCustomer(string customerId)
    {
        _customerId = customerId;
        return this;
    }

    public OrderBuilder AddItem(string sku, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "A quantidade deve ser maior que zero.");
        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "O preço não pode ser negativo.");

        _items.Add(new OrderItem(sku, quantity, unitPrice));
        return this;
    }

    public OrderBuilder ShipTo(string street, string city, string zipCode)
    {
        _shippingAddress = new Address(street, city, zipCode);
        return this;
    }

    public OrderBuilder WithCoupon(string couponCode)
    {
        _couponCode = couponCode;
        return this;
    }

    public OrderBuilder WithNotes(string notes)
    {
        _notes = notes;
        return this;
    }

    public Order Build()
    {
        if (string.IsNullOrWhiteSpace(_customerId))
            throw new InvalidOperationException("O pedido precisa de um cliente.");
        if (_items.Count == 0)
            throw new InvalidOperationException("O pedido precisa de pelo menos um item.");
        if (_shippingAddress is null)
            throw new InvalidOperationException("O pedido precisa de um endereço de entrega.");

        return new Order(_customerId, _items.ToList(), _shippingAddress, _couponCode, _notes);
    }
}

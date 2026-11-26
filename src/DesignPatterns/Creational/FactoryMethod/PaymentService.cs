namespace DesignPatterns.Creational.FactoryMethod;

public sealed record PaymentResult(bool Approved, string Method, decimal Amount, decimal Fee, string Message);

public interface IPaymentProcessor
{
    string Method { get; }
    decimal CalculateFee(decimal amount);
    bool Authorize(decimal amount);
}

/// <summary>
/// Creator. Define o fluxo de pagamento e deixa para as subclasses
/// a decisão de qual processador instanciar (o "factory method").
/// </summary>
public abstract class PaymentService
{
    protected abstract IPaymentProcessor CreateProcessor();

    public PaymentResult Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "O valor deve ser maior que zero.");

        var processor = CreateProcessor();
        var fee = processor.CalculateFee(amount);

        return processor.Authorize(amount + fee)
            ? new PaymentResult(true, processor.Method, amount, fee, "Pagamento aprovado.")
            : new PaymentResult(false, processor.Method, amount, fee, "Pagamento recusado.");
    }
}

public sealed class PixPaymentService : PaymentService
{
    protected override IPaymentProcessor CreateProcessor() => new PixProcessor();
}

public sealed class CreditCardPaymentService(decimal creditLimit) : PaymentService
{
    protected override IPaymentProcessor CreateProcessor() => new CreditCardProcessor(creditLimit);
}

public sealed class PixProcessor : IPaymentProcessor
{
    public string Method => "Pix";

    public decimal CalculateFee(decimal amount) => 0m;

    public bool Authorize(decimal amount) => true;
}

public sealed class CreditCardProcessor(decimal creditLimit) : IPaymentProcessor
{
    private const decimal FeeRate = 0.035m;

    public string Method => "Cartão de crédito";

    public decimal CalculateFee(decimal amount) => Math.Round(amount * FeeRate, 2);

    public bool Authorize(decimal amount) => amount <= creditLimit;
}

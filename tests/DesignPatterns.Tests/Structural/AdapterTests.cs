using DesignPatterns.Structural.Adapter;

namespace DesignPatterns.Tests.Structural;

public class AdapterTests
{
    [Fact]
    public void Converts_kilograms_and_parses_legacy_xml()
    {
        IShippingCalculator calculator = new LegacyFreightAdapter(new LegacyFreightService());

        var quote = calculator.Quote("01310-100", 2m);

        Assert.Equal(24.00m, quote.Price);
        Assert.Equal(2, quote.DeliveryDays);
    }

    [Fact]
    public void Sends_normalized_values_to_legacy_service()
    {
        var legacy = new SpyFreightService();
        var adapter = new LegacyFreightAdapter(legacy);

        adapter.Quote("80010-000", 1.2345m);

        Assert.Equal("80010000", legacy.ReceivedCep);
        Assert.Equal(1235, legacy.ReceivedGrams);
    }

    private sealed class SpyFreightService : LegacyFreightService
    {
        public string? ReceivedCep { get; private set; }
        public int ReceivedGrams { get; private set; }

        public override string CalculateFreight(string cep, int weightInGrams)
        {
            ReceivedCep = cep;
            ReceivedGrams = weightInGrams;
            return base.CalculateFreight(cep, weightInGrams);
        }
    }
}

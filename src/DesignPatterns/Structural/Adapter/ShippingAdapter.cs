using System.Globalization;
using System.Xml.Linq;

namespace DesignPatterns.Structural.Adapter;

public sealed record ShippingQuote(decimal Price, int DeliveryDays);

/// <summary>Interface que o restante da aplicação espera usar.</summary>
public interface IShippingCalculator
{
    ShippingQuote Quote(string zipCode, decimal weightKg);
}

/// <summary>
/// Serviço legado de uma transportadora: recebe o peso em gramas e responde em XML.
/// Não podemos alterá-lo.
/// </summary>
public class LegacyFreightService
{
    public virtual string CalculateFreight(string cep, int weightInGrams)
    {
        var price = 15m + weightInGrams / 1000m * 4.5m;
        var days = cep.StartsWith('0') ? 2 : 5;

        return $"<freight><value>{price.ToString("F2", CultureInfo.InvariantCulture)}</value><days>{days}</days></freight>";
    }
}

/// <summary>
/// Adapter: traduz a interface moderna para a do serviço legado
/// (quilos para gramas na ida, XML para objeto na volta).
/// </summary>
public sealed class LegacyFreightAdapter(LegacyFreightService legacyService) : IShippingCalculator
{
    public ShippingQuote Quote(string zipCode, decimal weightKg)
    {
        var normalizedZip = zipCode.Replace("-", string.Empty);
        var grams = (int)Math.Ceiling(weightKg * 1000);

        var xml = XDocument.Parse(legacyService.CalculateFreight(normalizedZip, grams));
        var root = xml.Root ?? throw new FormatException("Resposta vazia do serviço de frete.");

        var price = decimal.Parse(root.Element("value")!.Value, CultureInfo.InvariantCulture);
        var days = int.Parse(root.Element("days")!.Value, CultureInfo.InvariantCulture);

        return new ShippingQuote(price, days);
    }
}

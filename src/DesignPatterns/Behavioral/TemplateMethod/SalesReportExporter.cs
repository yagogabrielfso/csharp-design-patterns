using System.Globalization;
using System.Text;

namespace DesignPatterns.Behavioral.TemplateMethod;

public sealed record SaleRecord(DateOnly Date, string Product, int Quantity, decimal Total);

/// <summary>
/// O método <see cref="Export"/> fixa o roteiro (cabeçalho, linhas, rodapé).
/// As subclasses mudam só os passos de formatação.
/// </summary>
public abstract class SalesReportExporter
{
    protected static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public string Export(IEnumerable<SaleRecord> sales)
    {
        var records = sales.OrderBy(sale => sale.Date).ToList();
        var builder = new StringBuilder();

        builder.AppendLine(Header());
        foreach (var record in records)
            builder.AppendLine(Row(record));

        if (IncludeTotal)
            builder.AppendLine(Footer(records.Sum(record => record.Total)));

        return builder.ToString().TrimEnd();
    }

    /// <summary>Gancho opcional: as subclasses podem desligar o rodapé.</summary>
    protected virtual bool IncludeTotal => true;

    protected abstract string Header();
    protected abstract string Row(SaleRecord record);
    protected abstract string Footer(decimal total);
}

public sealed class CsvSalesReportExporter : SalesReportExporter
{
    protected override bool IncludeTotal => false;

    protected override string Header() => "date;product;quantity;total";

    protected override string Row(SaleRecord record) =>
        string.Join(';', record.Date.ToString("yyyy-MM-dd", Culture), record.Product, record.Quantity, record.Total.ToString("F2", Culture));

    protected override string Footer(decimal total) => string.Empty;
}

public sealed class MarkdownSalesReportExporter : SalesReportExporter
{
    protected override string Header() =>
        "| Data | Produto | Qtd | Total |" + Environment.NewLine + "|---|---|---:|---:|";

    protected override string Row(SaleRecord record) =>
        $"| {record.Date.ToString("dd/MM/yyyy", Culture)} | {record.Product} | {record.Quantity} | {record.Total.ToString("F2", Culture)} |";

    protected override string Footer(decimal total) =>
        $"| **Total** | | | **{total.ToString("F2", Culture)}** |";
}

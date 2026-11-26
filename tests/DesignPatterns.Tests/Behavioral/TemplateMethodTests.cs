using DesignPatterns.Behavioral.TemplateMethod;

namespace DesignPatterns.Tests.Behavioral;

public class TemplateMethodTests
{
    private static readonly SaleRecord[] Sales =
    [
        new(new DateOnly(2026, 3, 2), "Monitor", 1, 899.90m),
        new(new DateOnly(2026, 3, 1), "Cabo HDMI", 2, 59.80m)
    ];

    [Fact]
    public void Csv_export_sorts_by_date_and_has_no_footer()
    {
        var csv = new CsvSalesReportExporter().Export(Sales);
        var lines = csv.Split(Environment.NewLine);

        Assert.Equal(3, lines.Length);
        Assert.Equal("date;product;quantity;total", lines[0]);
        Assert.Equal("2026-03-01;Cabo HDMI;2;59.80", lines[1]);
    }

    [Fact]
    public void Markdown_export_includes_total()
    {
        var markdown = new MarkdownSalesReportExporter().Export(Sales);

        Assert.StartsWith("| Data | Produto | Qtd | Total |", markdown);
        Assert.Contains("| 01/03/2026 | Cabo HDMI | 2 | 59.80 |", markdown);
        Assert.EndsWith("| **Total** | | | **959.70** |", markdown);
    }
}

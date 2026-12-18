using CrmApp;
using CrmApp.Data;

namespace CrmApp.Tests;

public class ReportTests
{
    private readonly CustomerReport _report;

    public ReportTests()
    {
        var customers = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test", Status = "Active", DealValue = 1250.10 },
            new Customer { Id = 2, Name = "Bo", Email = "bo@example.test", Status = "Active", DealValue = 980.20 },
            new Customer { Id = 3, Name = "Cecilia", Email = "cecilia@example.test", Status = "Lead", DealValue = 5000 },
        });

        _report = new CustomerReport(customers);
    }

    [Fact]
    public void Stats_lists_each_status_with_count_and_average()
    {
        var stats = _report.Stats();

        Assert.Contains("Active: 2 st, snitt 1115,15 kr\n", stats);
        Assert.Contains("Lead: 1 st, snitt 5000,00 kr\n", stats);
    }

    [Fact]
    public void Stats_leaves_out_statuses_without_customers()
    {
        Assert.DoesNotContain("Lost", _report.Stats());
    }

    [Fact]
    public void Csv_export_lists_one_customer_per_line()
    {
        var lines = _report.ExportCsv().TrimEnd('\n').Split('\n');

        Assert.Equal("id;namn;epost", lines[0]);
        Assert.Equal(4, lines.Length);
    }

    [Fact]
    public void Csv_export_escapes_a_quote_by_doubling_it()
    {
        var repo = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Råd\"givare", Email = "rad@example.test" },
        });

        var csv = new CustomerReport(repo).ExportCsv();

        Assert.Contains("\"Råd\"\"givare\"", csv);
    }

    [Fact]
    public void Csv_export_leaves_plain_values_unchanged()
    {
        var lines = _report.ExportCsv().TrimEnd('\n').Split('\n');

        Assert.Equal("1;Anna;anna@example.test", lines[1]);
    }

    [Fact]
    public void Money_is_formatted_with_two_decimals()
    {
        Assert.Equal("1250,10 kr", Money.Format(1250.1));
    }
}

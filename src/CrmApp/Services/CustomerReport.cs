using System.Text;

namespace CrmApp;

public interface ICustomerReport
{
    string Stats();
    string ExportCsv();
}

public class CustomerReport : ICustomerReport
{
    private readonly Data.ICustomerRepository _customers;

    public CustomerReport(Data.ICustomerRepository customers)
    {
        _customers = customers;
    }

    public string Stats()
    {
        var active = new StatusTotal();
        var leads = new StatusTotal();
        var lost = new StatusTotal();

        foreach (var customer in _customers.GetAll())
        {
            if (customer.Status == CustomerStatus.Active) active.Add(customer.DealValue);
            else if (customer.Status == CustomerStatus.Lead) leads.Add(customer.DealValue);
            else if (customer.Status == CustomerStatus.Lost) lost.Add(customer.DealValue);
        }

        var text = new StringBuilder();
        active.WriteTo(text, CustomerStatus.Active);
        leads.WriteTo(text, CustomerStatus.Lead);
        lost.WriteTo(text, CustomerStatus.Lost);
        return text.ToString();
    }

    public string ExportCsv()
    {
        var csv = new StringBuilder("id;namn;epost\n");
        foreach (var customer in _customers.GetAll())
            csv.Append(customer.Id)
                .Append(';').Append(Escape(customer.Name))
                .Append(';').Append(Escape(customer.Email))
                .Append('\n');
        return csv.ToString();
    }

    private static string Escape(string value)
    {
        if (!value.Contains(';') && !value.Contains('"') && !value.Contains('\n'))
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private class StatusTotal
    {
        private int _count;
        private double _value;

        public void Add(double value)
        {
            _count++;
            _value += value;
        }

        public void WriteTo(StringBuilder text, string status)
        {
            if (_count == 0) return;

            text.Append(status)
                .Append(": ")
                .Append(_count)
                .Append(" st, snitt ")
                .Append(Money.Format(_value / _count))
                .Append('\n');
        }
    }
}

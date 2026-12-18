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
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in _customers.GetAll())
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        Console.WriteLine(r);
        return r;
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in _customers.GetAll())
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}

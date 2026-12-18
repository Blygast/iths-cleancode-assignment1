namespace CrmApp.Pricing;

public class StudentPriceRule : IPriceRule
{
    private const double VatRate = 1.25;
    private const double Discount = 0.15;

    public string CustomerType => "Student";

    public double Apply(double price) => (price - price * Discount) * VatRate;
}

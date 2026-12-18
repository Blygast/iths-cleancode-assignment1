namespace CrmApp.Pricing;

public class StandardPriceRule : IPriceRule
{
    private const double VatRate = 1.25;

    public string CustomerType => "Standard";

    public double Apply(double price) => price * VatRate;
}

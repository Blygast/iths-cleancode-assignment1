namespace CrmApp.Pricing;

public class PremiumPriceRule : IPriceRule
{
    private const double VatRate = 1.25;
    private const double Discount = 0.10;

    public string CustomerType => "Premium";

    public double Apply(double price) => (price - price * Discount) * VatRate;
}

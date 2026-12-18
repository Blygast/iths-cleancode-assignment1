namespace CrmApp.Pricing;

public class VipPriceRule : IPriceRule
{
    private const double VatRate = 1.25;
    private const double Discount = 0.20;

    public string CustomerType => "VIP";

    public double Apply(double price) => price * VatRate - price * Discount;
}

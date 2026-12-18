namespace CrmApp.Pricing;

public interface IPriceRule
{
    string CustomerType { get; }
    double Apply(double price);
}

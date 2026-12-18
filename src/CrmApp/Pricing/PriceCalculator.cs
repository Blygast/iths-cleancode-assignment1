namespace CrmApp.Pricing;

public interface IPriceCalculator
{
    IReadOnlyCollection<string> CustomerTypes { get; }
    double Calculate(string customerType, double price);
}

public class PriceCalculator : IPriceCalculator
{
    private readonly Dictionary<string, IPriceRule> _rules;
    private readonly IPriceRule _fallback = new StandardPriceRule();

    public PriceCalculator(IEnumerable<IPriceRule> rules)
    {
        _rules = rules.ToDictionary(r => r.CustomerType);
    }

    public IReadOnlyCollection<string> CustomerTypes => _rules.Keys;

    public double Calculate(string customerType, double price) =>
        _rules.TryGetValue(customerType, out var rule) ? rule.Apply(price) : _fallback.Apply(price);
}

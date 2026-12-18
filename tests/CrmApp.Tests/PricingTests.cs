using CrmApp;

namespace CrmApp.Tests;

public class PricingTests
{
    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var customer = new Customer { Type = "Standard" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var customer = new Customer { Type = "Premium" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var customer = new Customer { Type = "VIP" };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal(105, result);
    }
}

public class HelpersTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }

    [Fact]
    public void Email_with_only_at_sign_is_accepted()
    {
        Assert.True(Helpers.IsValidEmail("@"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("anna@"));
    }
}

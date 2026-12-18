using CrmApp;
using CrmApp.Pricing;

namespace CrmApp.Tests;

public class PricingTests
{
    private static PriceCalculator CreateCalculator() => new(new IPriceRule[]
    {
        new StandardPriceRule(),
        new PremiumPriceRule(),
        new VipPriceRule(),
        new StudentPriceRule(),
    });

    [Fact]
    public void Standard_customer_pays_price_plus_vat()
    {
        var result = CreateCalculator().Calculate("Standard", 100);

        Assert.Equal(125, result);
    }

    [Fact]
    public void Premium_customer_gets_ten_percent_off_before_vat()
    {
        var result = CreateCalculator().Calculate("Premium", 100);

        Assert.Equal(112.5, result);
    }

    [Fact]
    public void Vip_customer_pays_105_for_a_price_of_100()
    {
        var result = CreateCalculator().Calculate("VIP", 100);

        Assert.Equal(105, result);
    }

    [Fact]
    public void Student_customer_gets_fifteen_percent_off_before_vat()
    {
        var result = CreateCalculator().Calculate("Student", 100);

        Assert.Equal(106.25, result);
    }

    [Fact]
    public void Student_is_one_of_the_customer_types()
    {
        Assert.Contains("Student", CreateCalculator().CustomerTypes);
    }
}

public class EmailAddressTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(EmailAddress.IsValid("anna@example.test"));
    }

    [Fact]
    public void Email_with_only_at_sign_is_invalid()
    {
        Assert.False(EmailAddress.IsValid("@"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.False(EmailAddress.IsValid("anna@"));
    }

    [Fact]
    public void Email_without_local_part_is_invalid()
    {
        Assert.False(EmailAddress.IsValid("@example.test"));
    }

    [Fact]
    public void Email_without_a_dot_in_the_domain_is_invalid()
    {
        Assert.False(EmailAddress.IsValid("anna@example"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("anna")]
    [InlineData("anna @example.test")]
    public void Email_that_is_not_an_address_is_invalid(string email)
    {
        Assert.False(EmailAddress.IsValid(email));
    }
}

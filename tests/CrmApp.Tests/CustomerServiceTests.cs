using CrmApp;
using CrmApp.Data;

namespace CrmApp.Tests;

public class CustomerServiceTests
{
    private readonly CustomerService _svc;
    private readonly RecordingMailSender _mail = new();

    public CustomerServiceTests()
    {
        var customers = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        });

        _svc = new CustomerService(customers, _mail);
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _svc.Search("anna");

        Assert.Single(result);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_3()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _svc.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Archiving_a_premium_customer_is_not_supported()
    {
        Assert.Throws<NotSupportedException>(() => _svc.Archive(2));
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _svc.GetTotalValue();

        Assert.Equal(2230.3, total);
    }

    [Fact]
    public void Adding_a_customer_sends_a_welcome_mail()
    {
        var customer = new Customer { Name = "Cecilia", Email = "cecilia@example.test" };

        _svc.Add(customer);

        Assert.Same(customer, Assert.Single(_mail.Sent));
    }
}

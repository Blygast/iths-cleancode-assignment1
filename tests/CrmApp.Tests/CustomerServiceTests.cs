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
            new Customer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        });

        _svc = new CustomerService(customers, new InMemoryNoteRepository(), _mail, new CustomerValidator());
    }

    [Fact]
    public void The_default_repository_is_seeded_with_eleven_customers()
    {
        Assert.Equal(11, new InMemoryCustomerRepository().GetAll().Count);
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
    public void Add_after_delete_does_not_reuse_the_id_of_the_deleted_customer()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(4, newCustomer.Id);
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
    public void Archiving_a_premium_customer_sets_the_status_to_arkiverad()
    {
        _svc.Archive(2);

        Assert.Equal("Arkiverad", _svc.GetById(2)!.Status);
    }

    [Fact]
    public void Archiving_is_saved_through_the_repository()
    {
        var repo = new DetachingCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 100 },
        });
        var service = new CustomerService(repo, new InMemoryNoteRepository(), new RecordingMailSender(), new CustomerValidator());

        service.Archive(1);

        Assert.Equal("Arkiverad", repo.GetById(1)!.Status);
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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_without_a_name_is_rejected(string name)
    {
        var ex = Assert.Throws<ValidationException>(() =>
            _svc.Add(new Customer { Name = name, Email = "namn@example.test" }));

        Assert.Equal("Namn saknas", ex.Message);
    }

    [Fact]
    public void Add_without_an_email_is_rejected()
    {
        var ex = Assert.Throws<ValidationException>(() =>
            _svc.Add(new Customer { Name = "Cecilia", Email = "" }));

        Assert.Equal("Epost saknas", ex.Message);
    }

    [Fact]
    public void Add_with_an_invalid_email_is_rejected()
    {
        var ex = Assert.Throws<ValidationException>(() =>
            _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia.example.test" }));

        Assert.Equal("Ogiltig e-post", ex.Message);
    }

    [Fact]
    public void Add_with_an_email_that_already_exists_is_rejected()
    {
        var ex = Assert.Throws<ValidationException>(() =>
            _svc.Add(new Customer { Name = "Cecilia", Email = "anna@example.test" }));

        Assert.Equal("Epost finns redan", ex.Message);
    }

    [Fact]
    public void Add_with_an_email_that_differs_only_in_case_is_rejected()
    {
        var ex = Assert.Throws<ValidationException>(() =>
            _svc.Add(new Customer { Name = "Cecilia", Email = "ANNA@example.test" }));

        Assert.Equal("Epost finns redan", ex.Message);
    }

    [Fact]
    public void Update_to_an_email_used_by_someone_else_is_rejected()
    {
        var changed = new Customer { Id = 2, Name = "Bo Testsson", Email = "anna@example.test" };

        var ex = Assert.Throws<ValidationException>(() => _svc.Update(changed));

        Assert.Equal("Epost finns redan", ex.Message);
    }

    [Fact]
    public void The_customer_list_pages_ten_at_a_time()
    {
        var repo = new InMemoryCustomerRepository(Enumerable.Range(1, 11)
            .Select(i => new Customer { Id = i, Name = "Kund " + i, Email = "kund" + i + "@example.test" }));
        var service = new CustomerService(repo, new InMemoryNoteRepository(), new RecordingMailSender(), new CustomerValidator());

        var first = service.GetPage("", CustomerSort.Name, 0, 10);
        var second = service.GetPage("", CustomerSort.Name, 1, 10);

        Assert.Equal(10, first.Items.Count);
        Assert.True(first.HasNext);
        Assert.Single(second.Items);
        Assert.False(second.HasNext);
    }
}

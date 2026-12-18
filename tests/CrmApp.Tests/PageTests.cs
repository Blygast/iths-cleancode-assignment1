using Bunit;
using CrmApp.Components.Pages;
using CrmApp.Data;
using CrmApp.Pricing;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class PageTests : BunitContext
{
    private readonly RecordingMailSender _mail = new();

    public PageTests()
    {
        var customers = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 100 },
        });
        var notes = new InMemoryNoteRepository(new List<Note>
        {
            new Note { Id = 1, CustomerId = 99, Text = "Ring om offerten", Due = DateTime.Today },
        });

        Services.AddSingleton<ICustomerService>(new CustomerService(customers, notes, _mail, new CustomerValidator()));
        Services.AddSingleton<INoteService>(new NoteService(notes));
        Services.AddSingleton<ICustomerReport>(new CustomerReport(customers));
        Services.AddSingleton<IPriceCalculator>(new PriceCalculator(new IPriceRule[]
        {
            new StandardPriceRule(),
            new PremiumPriceRule(),
            new VipPriceRule(),
            new StudentPriceRule(),
        }));
    }

    [Fact]
    public void Save_with_an_existing_epost_shows_the_message()
    {
        var page = Render<Customers>();

        page.Find("input[placeholder='Namn']").Change("Cecilia");
        page.Find("input[placeholder='Epost']").Change("anna@example.test");
        page.FindAll("button").Single(b => b.TextContent.Trim() == "Spara").Click();

        Assert.Contains("Epost finns redan", page.Find("p").TextContent);
    }

    [Fact]
    public void Notes_for_a_missing_customer_show_a_placeholder()
    {
        var page = Render<Notes>();

        Assert.Contains("(borttagen kund)", page.Find("table").TextContent);
    }
}

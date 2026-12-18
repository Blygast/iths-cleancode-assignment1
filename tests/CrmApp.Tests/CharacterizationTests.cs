using CrmApp;
using CrmApp.Data;
using CrmApp.Pricing;

namespace CrmApp.Tests;

public class CharacterizationTests
{
    private readonly InMemoryCustomerRepository _customerRepo;
    private readonly CustomerService _customers;
    private readonly NoteService _notes;

    public CharacterizationTests()
    {
        _customerRepo = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", Status = "Active", DealValue = 980.20 },
            new Customer { Id = 3, Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Type = "VIP", Status = "Lead", DealValue = 5000 },
        });

        var noteRepo = new InMemoryNoteRepository(new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Ring om offerten", Due = DateTime.Today.AddDays(-1) },
        });

        _customers = new CustomerService(_customerRepo, new RecordingMailSender(), new CustomerValidator());
        _notes = new NoteService(noteRepo);
    }

    [Fact]
    public void Search_by_name_is_case_sensitive()
    {
        Assert.Empty(_customers.Search("ANNA"));
    }

    [Fact]
    public void Search_by_company_ignores_case()
    {
        Assert.Single(_customers.Search("TESTBOLAGET"));
    }

    [Fact]
    public void Update_does_not_change_type_or_status()
    {
        var changed = new Customer
        {
            Id = 2,
            Name = "Bo Ny",
            Email = "bo.ny@example.test",
            Company = "Ny AB",
            Type = "VIP",
            Status = "Lost",
            DealValue = 10,
        };

        _customers.Update(changed);

        var stored = _customers.GetById(2)!;
        Assert.Equal("Bo Ny", stored.Name);
        Assert.Equal("Premium", stored.Type);
        Assert.Equal("Active", stored.Status);
    }

    [Fact]
    public void Update_of_an_unknown_customer_is_silently_ignored()
    {
        _customers.Update(new Customer { Id = 99, Name = "Ingen", Email = "ingen@example.test" });

        Assert.Null(_customers.GetById(99));
    }

    [Fact]
    public void Deleting_a_customer_keeps_the_notes_of_that_customer()
    {
        _customers.Delete(1);

        Assert.Single(_notes.GetAll());
    }

    [Fact]
    public void Total_value_includes_lost_customers()
    {
        _customerRepo.GetById(3)!.Status = "Lost";

        Assert.Equal(7230.3, _customers.GetTotalValue(), 3);
    }

    [Fact]
    public void Archived_customers_are_not_counted_in_stats()
    {
        _customers.Archive(1);

        var stats = new CustomerReport(_customerRepo).Stats();

        Assert.Contains("Active: 1 st", stats);
        Assert.Contains("Lead: 1 st", stats);
        Assert.DoesNotContain("Arkiverad", stats);
    }

    [Fact]
    public void Csv_export_does_not_escape_semicolons()
    {
        _customerRepo.Add(new Customer { Name = "Semikolon;Kund", Email = "semi@example.test", Company = "A;B" });

        var csv = new CustomerReport(_customerRepo).ExportCsv();

        Assert.Contains("4;Semikolon;Kund;semi@example.test", csv);
        Assert.DoesNotContain("\"", csv);
    }

    [Fact]
    public void A_new_note_does_not_reuse_the_id_of_a_deleted_note()
    {
        _notes.Delete(1);

        var note = new Note { CustomerId = 2, Text = "Ny anteckning", Due = DateTime.Today };
        _notes.Add(note);

        Assert.Equal(2, note.Id);
    }

    [Fact]
    public void Unknown_customer_type_is_priced_as_standard()
    {
        var calculator = new PriceCalculator(new IPriceRule[]
        {
            new StandardPriceRule(),
            new PremiumPriceRule(),
            new VipPriceRule(),
        });

        Assert.Equal(125, calculator.Calculate("Student", 100));
    }

    [Fact]
    public void Archiving_a_standard_customer_sets_the_status_to_arkiverad()
    {
        _customers.Archive(1);

        Assert.Equal("Arkiverad", _customers.GetById(1)!.Status);
    }
}

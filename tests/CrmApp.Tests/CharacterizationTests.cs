using CrmApp;
using CrmApp.Data;

namespace CrmApp.Tests;

public class CharacterizationTests
{
    private readonly InMemoryCustomerRepository _customers;
    private readonly CrmService _svc;

    public CharacterizationTests()
    {
        _customers = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = "Standard", Status = "Active", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", Status = "Active", DealValue = 980.20 },
            new Customer { Id = 3, Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Type = "VIP", Status = "Lead", DealValue = 5000 },
        });
        var notes = new InMemoryNoteRepository(new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Ring om offerten", Due = DateTime.Today.AddDays(-1) },
        });

        _svc = new CrmService(_customers, notes);
    }

    [Fact]
    public void Search_by_name_is_case_sensitive()
    {
        Assert.Empty(_svc.Search("ANNA"));
    }

    [Fact]
    public void Search_by_company_ignores_case()
    {
        Assert.Single(_svc.Search("TESTBOLAGET"));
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

        _svc.Update(changed);

        var stored = _svc.GetById(2)!;
        Assert.Equal("Bo Ny", stored.Name);
        Assert.Equal("Premium", stored.Type);
        Assert.Equal("Active", stored.Status);
    }

    [Fact]
    public void Update_of_an_unknown_customer_is_silently_ignored()
    {
        _svc.Update(new Customer { Id = 99, Name = "Ingen", Email = "ingen@example.test" });

        Assert.Null(_svc.GetById(99));
    }

    [Fact]
    public void Deleting_a_customer_keeps_the_notes_of_that_customer()
    {
        _svc.Delete(1);

        Assert.Single(_svc.GetNotes());
    }

    [Fact]
    public void Total_value_includes_lost_customers()
    {
        _customers.GetById(3)!.Status = "Lost";

        Assert.Equal(7230.3, _svc.GetTotalValue(), 3);
    }

    [Fact]
    public void Archived_customers_are_not_counted_in_stats()
    {
        _svc.Archive(1);

        var stats = _svc.Stats();

        Assert.Contains("Active: 1 st", stats);
        Assert.Contains("Lead: 1 st", stats);
        Assert.DoesNotContain("Arkiverad", stats);
    }

    [Fact]
    public void Csv_export_does_not_escape_semicolons()
    {
        _customers.Add(new Customer { Name = "Semikolon;Kund", Email = "semi@example.test", Company = "A;B" });

        var csv = _svc.ExportCsv();

        Assert.Contains("4;Semikolon;Kund;semi@example.test", csv);
        Assert.DoesNotContain("\"", csv);
    }

    [Fact]
    public void A_new_note_reuses_the_id_of_a_deleted_note()
    {
        _svc.DeleteNote(1);

        var note = new Note { CustomerId = 2, Text = "Ny anteckning", Due = DateTime.Today };
        _svc.AddNote(note);

        Assert.Equal(1, note.Id);
    }

    [Fact]
    public void Unknown_customer_type_is_priced_as_standard()
    {
        Assert.Equal(125, Pricing.Calc(new Customer { Type = "Student" }, 100));
    }

    [Fact]
    public void Archiving_a_standard_customer_sets_the_status_to_arkiverad()
    {
        _svc.Archive(1);

        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
    }
}

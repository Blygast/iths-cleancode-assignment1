using CrmApp;
using CrmApp.Data;

namespace CrmApp.Tests;

internal class RecordingMailSender : IWelcomeMailSender
{
    public List<Customer> Sent { get; } = new();

    public void Send(Customer customer) => Sent.Add(customer);
}

internal class DetachingCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    public DetachingCustomerRepository(IEnumerable<Customer> customers)
    {
        _customers = customers.Select(Clone).ToList();
    }

    public IReadOnlyList<Customer> GetAll() => _customers.Select(Clone).ToList();

    public Customer? GetById(int id)
    {
        var stored = _customers.FirstOrDefault(c => c.Id == id);
        return stored == null ? null : Clone(stored);
    }

    public void Add(Customer customer)
    {
        customer.Id = _customers.Count + 1;
        _customers.Add(Clone(customer));
    }

    public void Update(Customer customer)
    {
        var index = _customers.FindIndex(c => c.Id == customer.Id);
        if (index >= 0) _customers[index] = Clone(customer);
    }

    public void Delete(int id) => _customers.RemoveAll(c => c.Id == id);

    public bool EmailExists(string email, int exceptCustomerId = 0) =>
        _customers.Any(c => c.Id != exceptCustomerId
                            && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase));

    private static Customer Clone(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Email = customer.Email,
        Company = customer.Company,
        Type = customer.Type,
        Status = customer.Status,
        DealValue = customer.DealValue,
    };
}

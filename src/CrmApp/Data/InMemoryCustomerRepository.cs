namespace CrmApp.Data;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    public InMemoryCustomerRepository()
        : this(SeedData.Customers())
    {
    }

    public InMemoryCustomerRepository(IEnumerable<Customer> customers)
    {
        _customers = customers.ToList();
    }

    public IReadOnlyList<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer customer)
    {
        customer.Id = _customers.Count + 1;
        _customers.Add(customer);
    }

    public void Update(Customer customer)
    {
        var stored = GetById(customer.Id);
        if (stored == null) return;

        stored.Name = customer.Name;
        stored.Email = customer.Email;
        stored.Company = customer.Company;
        stored.DealValue = customer.DealValue;
    }

    public void Delete(int id) => _customers.RemoveAll(c => c.Id == id);

    public bool EmailExists(string email, int exceptCustomerId = 0) =>
        _customers.Any(c => c.Id != exceptCustomerId && c.Email == email);
}

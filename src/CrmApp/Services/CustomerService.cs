namespace CrmApp;

public class CustomerService : ICustomerService
{
    private readonly Data.ICustomerRepository _customers;
    private readonly Data.INoteRepository _notes;
    private readonly IWelcomeMailSender _mail;
    private readonly ICustomerValidator _validator;

    public CustomerService(
        Data.ICustomerRepository customers,
        Data.INoteRepository notes,
        IWelcomeMailSender mail,
        ICustomerValidator validator)
    {
        _customers = customers;
        _notes = notes;
        _mail = mail;
        _validator = validator;
    }

    public IReadOnlyList<Customer> GetAll() => _customers.GetAll();

    public Customer? GetById(int id) => _customers.GetById(id);

    public IReadOnlyList<Customer> Search(string query)
    {
        return _customers.GetAll()
            .Where(c => c.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                     || c.Company.Contains(query, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    public PagedResult<Customer> GetPage(string query, CustomerSort sort, int pageIndex, int pageSize)
    {
        var matches = Search(query);

        var sorted = sort switch
        {
            CustomerSort.Company => matches.OrderBy(c => c.Company, StringComparer.Ordinal),
            CustomerSort.DealValueDescending => matches.OrderByDescending(c => c.DealValue),
            _ => matches.OrderBy(c => c.Name, StringComparer.Ordinal),
        };

        return Paging.Page(sorted.ToList(), pageIndex, pageSize);
    }

    public void Add(Customer customer)
    {
        _validator.Validate(customer);

        if (_customers.EmailExists(customer.Email))
            throw new ValidationException("Epost finns redan");

        _customers.Add(customer);
        _mail.Send(customer);
    }

    public void Update(Customer customer)
    {
        var old = GetById(customer.Id);
        if (old == null) return;

        _validator.Validate(customer);

        if (_customers.EmailExists(customer.Email, customer.Id))
            throw new ValidationException("Epost finns redan");

        old.Name = customer.Name;
        old.Email = customer.Email;
        old.Company = customer.Company;
        old.DealValue = customer.DealValue;
        _customers.Update(old);
    }

    public void Delete(int id)
    {
        _customers.Delete(id);
        _notes.DeleteForCustomer(id);
    }

    public void Archive(int id)
    {
        var customer = GetById(id);
        if (customer == null) return;

        customer.Archive();
        _customers.Update(customer);
    }

    public double GetTotalValue() => _customers.GetAll().Sum(c => c.DealValue);
}

namespace CrmApp.Data;

public interface ICustomerRepository
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Update(Customer customer);
    void Delete(int id);
    bool EmailExists(string email, int exceptCustomerId = 0);
}

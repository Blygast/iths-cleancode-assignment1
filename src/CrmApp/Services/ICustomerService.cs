namespace CrmApp;

public interface ICustomerService
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    IReadOnlyList<Customer> Search(string query);
    void Add(Customer customer);
    void Update(Customer customer);
    void Delete(int id);
    void Archive(int id);
    double GetTotalValue();
}

namespace CrmApp;

public interface ICustomerService
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    IReadOnlyList<Customer> Search(string query);
    PagedResult<Customer> GetPage(string query, CustomerSort sort, int pageIndex, int pageSize);
    void Add(Customer customer);
    void Update(Customer customer);
    void Delete(int id);
    void Archive(int id);
    double GetTotalValue();
}

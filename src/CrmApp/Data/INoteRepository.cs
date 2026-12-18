namespace CrmApp.Data;

public interface INoteRepository
{
    IReadOnlyList<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
    void DeleteForCustomer(int customerId);
}

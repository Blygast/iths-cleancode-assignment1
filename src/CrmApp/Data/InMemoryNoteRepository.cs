namespace CrmApp.Data;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;

    public InMemoryNoteRepository()
        : this(SeedData.Notes())
    {
    }

    public InMemoryNoteRepository(IEnumerable<Note> notes)
    {
        _notes = notes.ToList();
    }

    public IReadOnlyList<Note> GetAll() => _notes;

    public void Add(Note note)
    {
        note.Id = _notes.Count + 1;
        _notes.Add(note);
    }

    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);

    public void DeleteForCustomer(int customerId) => _notes.RemoveAll(n => n.CustomerId == customerId);
}

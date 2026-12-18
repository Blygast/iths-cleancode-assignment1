namespace CrmApp.Data;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;
    private int _nextId;

    public InMemoryNoteRepository()
        : this(SeedData.Notes())
    {
    }

    public InMemoryNoteRepository(IEnumerable<Note> notes)
    {
        _notes = notes.ToList();
        _nextId = _notes.Count == 0 ? 1 : _notes.Max(n => n.Id) + 1;
    }

    public IReadOnlyList<Note> GetAll() => _notes;

    public void Add(Note note)
    {
        note.Id = _nextId++;
        _notes.Add(note);
    }

    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);

    public void DeleteForCustomer(int customerId) => _notes.RemoveAll(n => n.CustomerId == customerId);
}

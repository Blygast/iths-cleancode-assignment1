namespace CrmApp;

public interface INoteService
{
    IReadOnlyList<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}

public class NoteService : INoteService
{
    private readonly Data.INoteRepository _notes;

    public NoteService(Data.INoteRepository notes)
    {
        _notes = notes;
    }

    public IReadOnlyList<Note> GetAll() => _notes.GetAll();

    public void Add(Note note) => _notes.Add(note);

    public void Delete(int id) => _notes.Delete(id);
}

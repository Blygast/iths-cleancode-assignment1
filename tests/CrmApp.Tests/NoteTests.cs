using CrmApp;

namespace CrmApp.Tests;

public class NoteTests
{
    [Fact]
    public void A_note_due_today_is_not_overdue()
    {
        var note = new Note { Due = DateTime.Today };

        Assert.False(note.IsOverdue(DateTime.Today.AddHours(15)));
    }

    [Fact]
    public void A_note_due_yesterday_is_overdue()
    {
        var note = new Note { Due = DateTime.Today.AddDays(-1) };

        Assert.True(note.IsOverdue(DateTime.Today.AddHours(9)));
    }

    [Fact]
    public void A_done_note_is_never_overdue()
    {
        var note = new Note { Due = DateTime.Today.AddDays(-3), Done = true };

        Assert.False(note.IsOverdue(DateTime.Today));
    }
}

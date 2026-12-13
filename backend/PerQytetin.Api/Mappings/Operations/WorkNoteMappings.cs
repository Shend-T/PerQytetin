using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Mappings.Operations;

public static class WorkNoteMappings
{
    public static WorkNoteResponse ToWorkNoteResponse(this WorkNote note) =>
        new(note.Id, note.ReportId, note.AuthorId, note.Author.FullName, note.Body, note.CreatedAt);
}

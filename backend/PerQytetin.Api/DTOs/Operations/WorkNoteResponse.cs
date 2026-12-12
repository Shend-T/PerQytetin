namespace PerQytetin.Api.DTOs.Operations;

public record WorkNoteResponse(
    int Id,
    int ReportId,
    int AuthorId,
    string AuthorName,
    string Body,
    DateTime CreatedAt
);

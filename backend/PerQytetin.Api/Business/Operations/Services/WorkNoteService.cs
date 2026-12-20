using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public class WorkNoteService : IWorkNoteService
{
    public const int MaxBodyLength = 2000;

    private readonly AppDbContext _context;

    public WorkNoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WorkNoteResponse> CreateAsync(
        int reportId,
        WorkNoteRequest request,
        int authorId,
        CancellationToken ct
    )
    {
        var body = request.Body?.Trim();

        if (string.IsNullOrWhiteSpace(body))
            throw new BusinessRuleException("Shenimi nuk mund t'jete i zbrazt.");

        if (body.Length > MaxBodyLength)
            throw new BusinessRuleException(
                $"Note-i nuk mund t'ket me shume se {MaxBodyLength} karaktere."
            );

        var reportExists = await _context.Reports.AnyAsync(r => r.Id == reportId, ct);
        if (!reportExists)
            throw new NotFoundException("Raporti nuk u gjet");

        var author =
            await _context.Users.FirstOrDefaultAsync(u => u.Id == authorId, ct)
            ?? throw new UnauthorizedException("Nuk jeni te autorizuar");

        var note = new WorkNote
        {
            ReportId = reportId,
            AuthorId = author.Id,
            Author = author,
            Body = body,
            IsInternal = true,
            CreatedAt = DateTime.UtcNow,
        };

        _context.WorkNotes.Add(note);
        await _context.SaveChangesAsync(ct);

        return note.ToWorkNoteResponse();
    }

    public async Task<IReadOnlyList<WorkNoteResponse>> GetByReportAsync(
        int reportId,
        CancellationToken ct
    )
    {
        var reportExists = await _context.Reports.AnyAsync(r => r.Id == reportId, ct);
        if (!reportExists)
            throw new NotFoundException("Raporti nuk u gjet.");

        var notes = await _context
            .WorkNotes.AsNoTracking()
            .Where(n => n.ReportId == reportId)
            .Include(n => n.Author)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ToListAsync(ct);

        return notes.Select(n => n.ToWorkNoteResponse()).ToList();
    }
}

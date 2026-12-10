using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings;

namespace PerQytetin.Api.Business.Reporting;

public class ReportPhotoService
{
    private readonly AppDbContext _db;
    private readonly PhotoStorage _photoStorage;

    public ReportPhotoService(AppDbContext db, PhotoStorage photoStorage)
    {
        _db = db;
        _photoStorage = photoStorage;
    }

    public async Task<ReportPhotoResponse> GetByIdAsync(
        int id,
        int? currentUserId,
        CancellationToken cancellationToken = default
    )
    {
        var photo = await FindPhotoAsync(id, currentUserId, cancellationToken);
        return photo.ToResponse();
    }

    public async Task<ReportPhotoResponse> GetByReportIdAsync(
        int reportId,
        int? currentUserId,
        CancellationToken cancellationToken = default
    )
    {
        var photo = await _db.ReportPhotos
            .AsNoTracking()
            .Include(item => item.Report)
            .FirstOrDefaultAsync(item => item.ReportId == reportId, cancellationToken);

        if (photo is null)
        {
            throw new ReportNotFoundException("Fotografia nuk u gjet.");
        }

        EnsureCanView(photo, currentUserId);
        return photo.ToResponse();
    }

    public async Task DeleteAsync(
        int id,
        int currentUserId,
        IReadOnlyList<string> roles,
        CancellationToken cancellationToken = default
    )
    {
        var photo = await _db.ReportPhotos
            .Include(item => item.Report)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (photo is null)
        {
            throw new ReportNotFoundException("Fotografia nuk u gjet.");
        }

        if (photo.Report.CitizenId != currentUserId && !roles.Contains(AppRoles.Admin))
        {
            throw new ReportNotFoundException("Fotografia nuk u gjet.");
        }

        _db.ReportPhotos.Remove(photo);
        await _db.SaveChangesAsync(cancellationToken);
        _photoStorage.Delete(photo.FileUrl);
    }

    private async Task<ReportPhoto> FindPhotoAsync(
        int id,
        int? currentUserId,
        CancellationToken cancellationToken
    )
    {
        var photo = await _db.ReportPhotos
            .AsNoTracking()
            .Include(item => item.Report)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (photo is null)
        {
            throw new ReportNotFoundException("Fotografia nuk u gjet.");
        }

        EnsureCanView(photo, currentUserId);
        return photo;
    }

    private static void EnsureCanView(ReportPhoto photo, int? currentUserId)
    {
        if (photo.Report.Status == ReportStatus.Rejected && photo.Report.CitizenId != currentUserId)
        {
            throw new ReportNotFoundException("Fotografia nuk u gjet.");
        }
    }
}

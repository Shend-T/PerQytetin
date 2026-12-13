using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Business.Shared.Events;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings;

namespace PerQytetin.Api.Business.Reporting;

public class ReportService
{
    public const int PageSize = 20;
    private const long MaxPhotoSize = 5 * 1024 * 1024;

    private readonly AppDbContext _db;
    private readonly PhotoStorage _photoStorage;
    private readonly IDomainEventDispatcher _dispatcher;

    public ReportService(
        AppDbContext db,
        PhotoStorage photoStorage,
        IDomainEventDispatcher dispatcher
    )
    {
        _db = db;
        _photoStorage = photoStorage;
        _dispatcher = dispatcher;
    }

    public async Task<SubmitReportResult> SubmitReportAsync(
        SubmitReportRequest request,
        int citizenId,
        IFormFile photo,
        CancellationToken cancellationToken = default
    )
    {
        await ValidateSubmissionAsync(request, photo, cancellationToken);

        string? photoUrl = null;
        try
        {
            photoUrl = await _photoStorage.SaveAsync(photo, cancellationToken);
            var now = DateTime.UtcNow;
            var report = new Report
            {
                ReferenceCode = CreateReferenceCode(),
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                CategoryId = request.CategoryId,
                CitizenId = citizenId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Status = ReportStatus.Submitted,
                CreatedAt = now,
                Photo = new ReportPhoto
                {
                    FileUrl = photoUrl,
                    ContentType = photo.ContentType,
                    UploadedAt = now,
                },
            };

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
            _db.Reports.Add(report);
            await _db.SaveChangesAsync(cancellationToken);

            await _dispatcher.DispatchAsync(
                new ReportSubmitted(
                    report.Id,
                    report.ReferenceCode,
                    report.CitizenId,
                    report.CategoryId,
                    report.CreatedAt
                ),
                cancellationToken
            );

            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new SubmitReportResult(report.Id, report.ReferenceCode);
        }
        catch
        {
            if (photoUrl is not null)
            {
                _photoStorage.Delete(photoUrl);
            }

            throw;
        }
    }

    public async Task<PagedResponse<ReportListItem>> GetPublicReportsAsync(
        int? categoryId,
        ReportStatus? status,
        int page,
        CancellationToken cancellationToken = default
    )
    {
        ValidatePage(page);
        if (categoryId <= 0)
        {
            throw new ReportValidationException("Kategoria nuk eshte e vlefshme.");
        }

        var query = _db.Reports
            .AsNoTracking()
            .Include(report => report.Category)
            .Include(report => report.Photo)
            .Where(report => report.Status != ReportStatus.Rejected);

        if (categoryId.HasValue)
        {
            query = query.Where(report => report.CategoryId == categoryId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(report => report.Status == status.Value);
        }

        return await ReadPageAsync(query, page, cancellationToken);
    }

    public async Task<ReportDetailsResponse> GetReportDetailsAsync(
        string referenceCode,
        int? currentUserId,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(referenceCode))
        {
            throw new ReportNotFoundException("Raporti nuk u gjet.");
        }

        var report = await _db.Reports
            .AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.Photo)
            .FirstOrDefaultAsync(item => item.ReferenceCode == referenceCode.Trim(), cancellationToken);

        if (report is null)
        {
            throw new ReportNotFoundException("Raporti nuk u gjet.");
        }

        if (report.Status == ReportStatus.Rejected && report.CitizenId != currentUserId)
        {
            throw new ReportNotFoundException("Raporti nuk u gjet.");
        }

        return report.ToDetailsResponse();
    }

    public async Task<PagedResponse<ReportListItem>> GetMyReportsAsync(
        int citizenId,
        int page,
        CancellationToken cancellationToken = default
    )
    {
        ValidatePage(page);

        var query = _db.Reports
            .AsNoTracking()
            .Include(report => report.Category)
            .Include(report => report.Photo)
            .Where(report => report.CitizenId == citizenId);

        return await ReadPageAsync(query, page, cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetActiveCategoriesAsync(
        CancellationToken cancellationToken = default
    ) =>
        await _db.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse(category.Id, category.Name, category.Description))
            .ToListAsync(cancellationToken);

    private async Task<PagedResponse<ReportListItem>> ReadPageAsync(
        IQueryable<Report> query,
        int page,
        CancellationToken cancellationToken
    )
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var reports = await query
            .OrderByDescending(report => report.CreatedAt)
            .ThenByDescending(report => report.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<ReportListItem>(
            reports.Select(report => report.ToListItem()).ToList(),
            page,
            PageSize,
            totalCount
        );
    }

    private async Task ValidateSubmissionAsync(
        SubmitReportRequest request,
        IFormFile photo,
        CancellationToken cancellationToken
    )
    {
        if (request is null)
        {
            throw new ReportValidationException("Te dhenat e raportit duhen.");
        }

        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length > 200)
        {
            throw new ReportValidationException("Titulli duhet dhe nuk mund te kaloje 200 karaktere.");
        }

        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Trim().Length > 4000)
        {
            throw new ReportValidationException("Pershkrimi duhet dhe nuk mund te kaloje 4000 karaktere.");
        }

        if (request.CategoryId <= 0)
        {
            throw new ReportValidationException("Kategoria nuk eshte e vlefshme.");
        }

        if (request.Latitude < -90 || request.Latitude > 90)
        {
            throw new ReportValidationException("Latitude duhet te jete nga -90 deri ne 90.");
        }

        if (request.Longitude < -180 || request.Longitude > 180)
        {
            throw new ReportValidationException("Longitude duhet te jete nga -180 deri ne 180.");
        }

        ValidatePhoto(photo);

        var categoryExists = await _db.Categories.AnyAsync(
            category => category.Id == request.CategoryId && category.IsActive,
            cancellationToken
        );

        if (!categoryExists)
        {
            throw new ReportValidationException("Kategoria nuk ekziston ose nuk eshte aktive.");
        }
    }

    private static void ValidatePhoto(IFormFile photo)
    {
        if (photo is null || photo.Length == 0)
        {
            throw new ReportValidationException("Fotografia duhet.");
        }

        if (photo.Length > MaxPhotoSize)
        {
            throw new ReportValidationException("Fotografia nuk mund te jete me e madhe se 5 MB.");
        }

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (extension is not ".jpg" and not ".jpeg" and not ".png")
        {
            throw new ReportValidationException("Fotografia duhet te jete JPG ose PNG.");
        }

        if (photo.ContentType != "image/jpeg" && photo.ContentType != "image/png")
        {
            throw new ReportValidationException("Fotografia duhet te jete JPG ose PNG.");
        }
    }

    private static void ValidatePage(int page)
    {
        if (page < 1)
        {
            throw new ReportValidationException("Faqja duhet te jete 1 ose me e madhe.");
        }
    }

    private static string CreateReferenceCode() =>
        $"PQ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
}

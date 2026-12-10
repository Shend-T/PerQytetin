using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.DTOs.Reporting;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings;

namespace PerQytetin.Api.Business.Reporting;

public class CategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await _db.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse(category.Id, category.Name, category.Description))
            .ToListAsync(cancellationToken);

    public async Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return category?.ToResponse();
    }

    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ReportValidationException("Emri dhe pershkrimi i kategorise duhen.");
        }

        var name = request.Name.Trim();
        var description = request.Description.Trim();

        if (name.Length > 100)
        {
            throw new ReportValidationException("Emri i kategorise nuk mund te kaloje 100 karaktere.");
        }

        if (description.Length > 500)
        {
            throw new ReportValidationException("Pershkrimi i kategorise nuk mund te kaloje 500 karaktere.");
        }

        var exists = await _db.Categories.AnyAsync(
            category => category.Name == name,
            cancellationToken
        );

        if (exists)
        {
            throw new ReportValidationException("Kategoria me kete emer ekziston.");
        }

        var category = new Category
        {
            Name = name,
            Description = description,
            IsActive = true,
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync(cancellationToken);

        return category.ToResponse();
    }
}

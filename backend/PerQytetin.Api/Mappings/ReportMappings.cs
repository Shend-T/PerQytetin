using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.DTOs.Reporting;

namespace PerQytetin.Api.Mappings;

public static class ReportMappings
{
    public static ReportListItem ToListItem(this Report report) =>
        new(
            report.Id,
            report.ReferenceCode,
            report.Title,
            report.Category.Name,
            report.Status,
            report.CreatedAt,
            report.Latitude,
            report.Longitude,
            report.Photo?.FileUrl
        );

    public static ReportDetailsResponse ToDetailsResponse(this Report report) =>
        new(
            report.Id,
            report.ReferenceCode,
            report.Title,
            report.Description,
            report.Category.Name,
            report.Status,
            report.CreatedAt,
            report.Latitude,
            report.Longitude,
            report.Photo?.FileUrl
        );

    public static CategoryResponse ToResponse(this Category category) =>
        new(category.Id, category.Name, category.Description);
}

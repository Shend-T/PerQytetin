using System.Text.Json.Serialization;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.DTOs.Reporting;

public record SubmitReportRequest(
    string Title,
    string Description,
    int CategoryId,
    decimal Latitude,
    decimal Longitude
);

public record SubmitReportResult(int ReportId, string ReferenceCode);

public record ReportListItem(
    int Id,
    string ReferenceCode,
    string Title,
    string CategoryName,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] ReportStatus Status,
    DateTime CreatedAt,
    decimal Latitude,
    decimal Longitude,
    string? PhotoUrl
);

public record ReportDetailsResponse(
    int Id,
    string ReferenceCode,
    string Title,
    string Description,
    string CategoryName,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] ReportStatus Status,
    DateTime CreatedAt,
    decimal Latitude,
    decimal Longitude,
    string? PhotoUrl
);

public record CategoryResponse(int Id, string Name, string Description);

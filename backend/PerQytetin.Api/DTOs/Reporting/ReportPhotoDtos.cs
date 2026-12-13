namespace PerQytetin.Api.DTOs.Reporting;

public record ReportPhotoResponse(
    int Id,
    int ReportId,
    string FileUrl,
    string ContentType,
    DateTime UploadedAt
);

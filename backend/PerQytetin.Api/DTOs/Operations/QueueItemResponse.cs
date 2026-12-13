using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.DTOs.Operations;

public record QueueItemResponse(
    int ReportId,
    string ReferenceCode,
    string Title,
    string CategoryName,
    ReportStatus Status,
    DateTime CreatedAt
);

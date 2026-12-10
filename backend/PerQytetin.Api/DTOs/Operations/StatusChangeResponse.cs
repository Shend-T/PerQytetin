using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.DTOs.Operations;

public record StatusChangeResponse(
    int Id,
    int ReportId,
    ReportStatus? FromStatus,
    ReportStatus ToStatus,
    string? Note,
    DateTime ChangedAt
);

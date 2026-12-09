using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Shared.Events;

public record ReportStatusChanged(
    int ReportId,
    string ReferenceCode,
    ReportStatus FromStatus,
    ReportStatus ToStatus,
    int ChangedByUserId,
    DateTime ChangedAt,
    string? PublicNote
) : IDomainEvent;

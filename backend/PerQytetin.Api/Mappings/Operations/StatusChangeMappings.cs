using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;

namespace PerQytetin.Api.Mappings.Operations;

public static class StatusChangeMappings
{
    public static StatusChangeResponse ToStatusChangeResponse(this StatusChange change) =>
        new(
            change.Id,
            change.ReportId,
            change.FromStatus,
            change.ToStatus,
            change.Note,
            change.ChangedAt
        );
}

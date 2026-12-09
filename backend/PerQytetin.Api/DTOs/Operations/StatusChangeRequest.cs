using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.DTOs.Operations;

public record StatusChangeRequest(ReportStatus Status, string? Note);

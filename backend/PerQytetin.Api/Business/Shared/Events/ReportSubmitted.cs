namespace PerQytetin.Api.Business.Shared.Events;

public record ReportSubmitted(
    int ReportId,
    string ReferenceCode,
    int CitizenId,
    int CategoryId,
    DateTime SubmittedAt
) : IDomainEvent;

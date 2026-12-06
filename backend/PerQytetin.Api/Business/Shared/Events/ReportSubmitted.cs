namespace PerQytetin.Api.Business.Shared.Events;

/// <summary>
/// Publikohet nga Raportimi & Publikimi pasi raporti ruhet me sukses.
/// Konsumohet nga Abonimet & Agregimi (ReportSubmittedHandler).
/// Kontrata e rënë dakord në engagement-user-stories.md, seksioni 6.
/// </summary>
public record ReportSubmitted(
    int ReportId,
    string ReferenceCode,
    int CitizenId,
    int CategoryId,
    DateTime SubmittedAt
) : IDomainEvent;

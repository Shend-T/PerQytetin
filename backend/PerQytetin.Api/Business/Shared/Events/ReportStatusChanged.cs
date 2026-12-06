using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Shared.Events;

/// <summary>
/// Publikohet nga Shqyrtimi & Zgjidhja vetëm pas një tranzicioni të lejuar.
/// Konsumohet nga Abonimet & Agregimi (ReportStatusChangedHandler).
/// PublicNote: vetëm shënimi publik – shënimet e brendshme të punës nuk dërgohen kurrë.
/// </summary>
public record ReportStatusChanged(
    int ReportId,
    string ReferenceCode,
    ReportStatus FromStatus,
    ReportStatus ToStatus,
    int ChangedByUserId,
    DateTime ChangedAt,
    string? PublicNote
) : IDomainEvent;

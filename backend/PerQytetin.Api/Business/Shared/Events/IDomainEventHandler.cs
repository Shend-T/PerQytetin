namespace PerQytetin.Api.Business.Shared.Events;

/// <summary>
/// Vëzhguesi (Observer) i një ngjarjeje domeni.
/// Rregull: vëzhguesit vetëm shtojnë ndryshime në DbContext dhe NUK thërrasin SaveChangesAsync.
/// Publikuesi i ruan të gjitha me një SaveChangesAsync, që ndryshimi dhe efektet e tij
/// të jenë në të njëjtin transaksion (SAD 4.3.2, 5.3.7 – Konsistenca).
/// </summary>
public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken ct = default);
}

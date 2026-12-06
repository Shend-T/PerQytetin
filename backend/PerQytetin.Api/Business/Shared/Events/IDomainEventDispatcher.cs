namespace PerQytetin.Api.Business.Shared.Events;

/// <summary>
/// Shpërndan një ngjarje domeni te të gjithë vëzhguesit e regjistruar, në mënyrë sinkrone
/// dhe brenda të njëjtit scope (pra me të njëjtin AppDbContext).
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default)
        where TEvent : IDomainEvent;
}

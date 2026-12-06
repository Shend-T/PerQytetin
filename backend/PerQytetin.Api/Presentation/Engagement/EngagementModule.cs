using Microsoft.Extensions.DependencyInjection.Extensions;
using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Business.Engagement.Handlers;
using PerQytetin.Api.Business.Shared.Events;

namespace PerQytetin.Api.Presentation.Engagement;

/// <summary>
/// Regjistrimi i modulit Abonimet & Agregimi (SAD 7.2.1).
/// </summary>
public static class EngagementModule
{
    public static IServiceCollection AddEngagementModule(this IServiceCollection services)
    {
        services.AddDomainEvents();

        // Shtresa e biznesit
        services.AddScoped<SubscriptionService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<IEngagementFacade, EngagementFacade>();

        // Vëzhguesit (Observer)
        services.AddScoped<IDomainEventHandler<ReportSubmitted>, ReportSubmittedHandler>();
        services.AddScoped<IDomainEventHandler<ReportStatusChanged>, ReportStatusChangedHandler>();

        // Ndërfaqet e kërkuara – zëvendësohen kur Raportimi/Shqyrtimi regjistrojnë të tyret.
        services.TryAddScoped<IReportCatalog, PendingReportCatalog>();
        services.TryAddScoped<IOperationsMetrics, PendingOperationsMetrics>();

        return services;
    }

    public static IEndpointRouteBuilder MapEngagementEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapSubscriptionEndpoints();
        app.MapNotificationEndpoints();
        app.MapDashboardEndpoints();
        return app;
    }
}

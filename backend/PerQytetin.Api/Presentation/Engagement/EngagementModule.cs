using Microsoft.Extensions.DependencyInjection.Extensions;
using PerQytetin.Api.Business.Engagement;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Business.Engagement.Handlers;
using PerQytetin.Api.Business.Shared.Events;

namespace PerQytetin.Api.Presentation.Engagement;

public static class EngagementModule
{
    public static IServiceCollection AddEngagementModule(this IServiceCollection services)
    {
        services.AddDomainEvents();

        services.AddScoped<SubscriptionService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<IEngagementFacade, EngagementFacade>();

        services.AddScoped<IDomainEventHandler<ReportSubmitted>, ReportSubmittedHandler>();
        services.AddScoped<IDomainEventHandler<ReportStatusChanged>, ReportStatusChangedHandler>();

        // TryAdd: zëvendësohen kur Raportimi/Shqyrtimi regjistrojnë implementimet e tyre.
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

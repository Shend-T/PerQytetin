using PerQytetin.Api.Business.Engagement;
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

using System.Text.Json.Serialization;
using PerQytetin.Api.Business.Engagement.Contracts;
using PerQytetin.Api.Data.Engagement;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Business.Engagement;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public record SubscriptionDto(
    int ReportId,
    string ReportReferenceCode,
    string ReportTitle,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] ReportStatus ReportStatus,
    DateTime FollowedAt
);

public record NotificationDto(
    int Id,
    int ReportId,
    string ReportReferenceCode,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] NotificationType Type,
    string Message,
    bool IsRead,
    DateTime CreatedAt
);

public record DashboardDto(
    IReadOnlyDictionary<ReportStatus, int> CountsByStatus,
    IReadOnlyList<CategoryCount> CountsByCategory,
    TimeSpan? AverageResolutionTime
);

using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Api.Business.Operations.Policies;

public class StatusTransitionPolicy
{
    private static readonly IReadOnlyDictionary<ReportStatus, ReportStatus[]> AllowedTransitions =
        new Dictionary<ReportStatus, ReportStatus[]>
        {
            [ReportStatus.Submitted] = [ReportStatus.InReview, ReportStatus.Rejected],
            [ReportStatus.InReview] = [ReportStatus.Assigned, ReportStatus.Rejected],
            [ReportStatus.Assigned] = [ReportStatus.InProgress, ReportStatus.Rejected],
            [ReportStatus.InProgress] = [ReportStatus.Resolved],
            [ReportStatus.Resolved] = [],
            [ReportStatus.Rejected] = [],
        };

    public IReadOnlyCollection<ReportStatus> GetAllowedTargets(ReportStatus from) =>
        AllowedTransitions.TryGetValue(from, out var targets)
            ? targets
            : Array.Empty<ReportStatus>();

    public bool CanTransition(ReportStatus from, ReportStatus to) =>
        GetAllowedTargets(from).Contains(to);

    public void EnsureCanTransition(ReportStatus from, ReportStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidStatusTransitionException(
                $"Tranzicioni nga: {from}, ne: {to} nuk lejohet!"
            );
        }
    }
}

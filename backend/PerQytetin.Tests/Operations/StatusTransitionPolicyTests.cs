using PerQytetin.Api.Business.Operations;
using PerQytetin.Api.Business.Operations.Policies;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.Exceptions;

namespace PerQytetin.Tests.Operations;

public class StatusTransitionPolicyTests
{
    private readonly StatusTransitionPolicy _policy = new();

    // Nga SAD 4.4
    private static readonly (ReportStatus From, ReportStatus To)[] LegalTransitions =
    [
        (ReportStatus.Submitted, ReportStatus.InReview),
        (ReportStatus.Submitted, ReportStatus.Rejected),
        (ReportStatus.InReview, ReportStatus.Assigned),
        (ReportStatus.InReview, ReportStatus.Rejected),
        (ReportStatus.Assigned, ReportStatus.InProgress),
        (ReportStatus.Assigned, ReportStatus.Rejected),
        (ReportStatus.InProgress, ReportStatus.Resolved),
    ];

    public static IEnumerable<object[]> LegalPairs() =>
        LegalTransitions.Select(t => new object[] { t.From, t.To });

    // Cdo kombinim tranzicionesh (from, to) qe nuk jane te lejuara
    public static IEnumerable<object[]> IllegalPairs()
    {
        var all = Enum.GetValues<ReportStatus>();
        foreach (var from in all)
        {
            foreach (var to in all)
            {
                if (!LegalTransitions.Contains((from, to)))
                {
                    yield return new object[] { from, to };
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(LegalPairs))]
    public void CanTransition_LegalTransition_ReturnsTrue(ReportStatus from, ReportStatus to)
    {
        Assert.True(_policy.CanTransition(from, to));
    }

    [Theory]
    [MemberData(nameof(IllegalPairs))]
    public void CanTransition_IllegalTransition_ReturnsFalse(ReportStatus from, ReportStatus to)
    {
        Assert.False(_policy.CanTransition(from, to));
    }

    [Fact]
    public void CanTransition_SubmittedToResolved_IsForbidden()
    {
        Assert.False(_policy.CanTransition(ReportStatus.Submitted, ReportStatus.Resolved));
    }

    [Theory]
    [MemberData(nameof(LegalPairs))]
    public void EnsureCanTransition_LegalTransition_DoesNotThrow(ReportStatus from, ReportStatus to)
    {
        var exception = Record.Exception(() => _policy.EnsureCanTransition(from, to));

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(IllegalPairs))]
    public void EnsureCanTransition_IllegalTransition_Throws(ReportStatus from, ReportStatus to)
    {
        Assert.Throws<InvalidStatusTransitionException>(() =>
            _policy.EnsureCanTransition(from, to)
        );
    }

    [Theory]
    [InlineData(ReportStatus.Resolved)]
    [InlineData(ReportStatus.Rejected)]
    public void GetAllowedTargets_FinalStatus_ReturnsNothing(ReportStatus finalStatus)
    {
        Assert.Empty(_policy.GetAllowedTargets(finalStatus));
    }

    [Theory]
    [InlineData(ReportStatus.Submitted)]
    [InlineData(ReportStatus.InReview)]
    [InlineData(ReportStatus.Assigned)]
    [InlineData(ReportStatus.InProgress)]
    [InlineData(ReportStatus.Resolved)]
    [InlineData(ReportStatus.Rejected)]
    public void GetAllowedTargets_MatchesDocumentedTable(ReportStatus from)
    {
        var expected = LegalTransitions.Where(t => t.From == from).Select(t => t.To);

        Assert.Equal(expected.Order(), _policy.GetAllowedTargets(from).Order());
    }

    // Deshton nese dikush shton ReportStatus pa kallxu tranzicionet
    [Fact]
    public void EveryStatus_IsCoveredByTheDocumentedTable()
    {
        var statusesInTable = LegalTransitions.SelectMany(t => new[] { t.From, t.To }).Distinct();

        foreach (var status in Enum.GetValues<ReportStatus>())
        {
            Assert.Contains(status, statusesInTable);
        }
    }
}

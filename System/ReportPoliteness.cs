using Burcat.API.Development;
using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API.System
{
    [BurcatIdentity("2054690c-420a-4bd2-ad7b-0a9cc4cb2a79")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidatePolitenessReport))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create)]
    [Description("A report that content has an incorrect rating for sensitive themes.")]
    public class ReportPoliteness : BurcatObject, IReport
    {
        public BurcatIdentifier<Member> Reporter { get; }
        public BurcatIdentifier<IReport.IReportable> Accused { get; }
        public BurcatIdentifier<Politeness> ExpectedPoliteness { get; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateDateEqualOrUnderNow))]
        public DateTime SetIn { get; }

        public ReportPoliteness(BurcatIdentifier<Member> reporter, BurcatIdentifier<IReport.IReportable> message, BurcatIdentifier<Politeness> expectedPoliteness, DateTime setIn = default) { Reporter = reporter; Accused = message; ExpectedPoliteness = expectedPoliteness; SetIn = setIn == default ? DateTime.Now : setIn; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => ShouldModify(member) || (DevOps.GetGrade(member) & DevOpsGrade.Moderator) == DevOpsGrade.Moderator;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && Reporter == member;

        public override object?[] GetBurcatConstructionValues() => [Reporter, Accused, ExpectedPoliteness, SetIn];
    }
}

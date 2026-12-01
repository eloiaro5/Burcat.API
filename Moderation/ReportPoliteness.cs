using Burcat.API.Development;
using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API.Moderation
{
    [BurcatIdentity("2054690c-420a-4bd2-ad7b-0a9cc4cb2a79")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidatePolitenessReport))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create)]
    [Description("A report that content has an incorrect rating for sensitive themes.")]
    [DisplayName("Content rating report")]
    public class ReportPoliteness : BurcatObject, IReport
    {
        public BurcatIdentifier<Member> Reporter { get; }
        public BurcatIdentifier<IReport.IReportable> Accused { get; }
        public BurcatIdentifier<Politeness> ExpectedPoliteness { get; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateDateEqualOrUnderNow))]
        public DateTime SetIn { get; }

        public ReportPoliteness(BurcatIdentifier<Member> reporter, BurcatIdentifier<IReport.IReportable> message, BurcatIdentifier<Politeness> expectedPoliteness, DateTime setIn = default) { Reporter = reporter; Accused = message; ExpectedPoliteness = expectedPoliteness; SetIn = setIn == default ? DateTime.Now : setIn; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
        {
            if ((operation & ~Burcat.API.Development.OpeartionLevel.All) != 0) return false;
            bool owner = member is not null && Reporter == member;
            if (!owner && (DevOps.GetGrade(member) & DevOpsGrade.Moderator) != DevOpsGrade.Moderator) return false;
            return operation == Burcat.API.Development.OpeartionLevel.SelectOnly || owner;
        }


        public override object?[] GetBurcatConstructionValues() => [Reporter, Accused, ExpectedPoliteness, SetIn];
    }
}

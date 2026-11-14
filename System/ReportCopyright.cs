using Burcat.API.Development;
using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using System.ComponentModel.DataAnnotations;

using System.ComponentModel;

namespace Burcat.API.System
{
    [BurcatIdentity("231a8cf7-f56f-44e1-86c4-6090e196c120")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateCopyrightReport))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create)]
    [Description("A report of possible copyright infringement, with a description and original source.")]
    public class ReportCopyright : BurcatObject, IReport
    {
        public BurcatIdentifier<Member> Reporter { get; }
        public BurcatIdentifier<IReport.IReportable> Accused { get; }
        [Length(32, 8192)]
        public string InfringementDescription { get; }
        public string URL { get; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateDateEqualOrUnderNow))]
        public DateTime SetIn { get; }

        public ReportCopyright(BurcatIdentifier<Member> reporter, BurcatIdentifier<IReport.IReportable> message, string infringementDescription, string url, DateTime setIn = default) { Reporter = reporter; Accused = message; InfringementDescription = infringementDescription; URL = url; SetIn = setIn == default ? DateTime.Now : setIn; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => ShouldModify(member) || (DevOps.GetGrade(member) & DevOpsGrade.Moderator) == DevOpsGrade.Moderator;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && Reporter == member;

        public override object?[] GetBurcatConstructionValues() => [Reporter, Accused, InfringementDescription, URL, SetIn];
    }
}

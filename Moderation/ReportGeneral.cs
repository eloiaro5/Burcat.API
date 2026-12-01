using Burcat.API.Development;
using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using System.ComponentModel.DataAnnotations;

using System.ComponentModel;

namespace Burcat.API.Moderation
{
    [BurcatIdentity("208599b5-4de4-4d94-9e85-7c80bb9d9f35")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateReportTarget))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create)]
    [Description("A report describing a problem with a message, member, faction, or application.")]
    [DisplayName("General report")]
    public class ReportGeneral : BurcatObject, IReport
    {
        public BurcatIdentifier<Member> Reporter { get; }
        public BurcatIdentifier<IReport.IReportable> Accused { get; }
        [Length(32, 8192)]
        public string Description { get; }
        public DateTime SetIn { get; }

        public ReportGeneral(BurcatIdentifier<Member> reporter, BurcatIdentifier<IReport.IReportable> message, string description, DateTime setIn = default) { Reporter = reporter; Accused = message; Description = description; SetIn = setIn == default ? DateTime.Now : setIn; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
        {
            if ((operation & ~Burcat.API.Development.OpeartionLevel.All) != 0) return false;
            bool owner = member is not null && Reporter == member;
            if (!owner && (DevOps.GetGrade(member) & DevOpsGrade.Moderator) != DevOpsGrade.Moderator) return false;
            return operation == Burcat.API.Development.OpeartionLevel.SelectOnly || owner;
        }


        public override object?[] GetBurcatConstructionValues() => [Reporter, Accused, Description, SetIn];
    }
}

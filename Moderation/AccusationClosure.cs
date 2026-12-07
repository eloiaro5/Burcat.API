using Burcat.API.Development;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Collections;
using BurcatProtocol.Transactions;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

using System.ComponentModel;

namespace Burcat.API.Moderation
{
    [BurcatIdentity("e1e24664-95d2-4936-8a9d-a8d23cc3d441")]
    [BurcatUnique(nameof(Report), nameof(ClosedIn))]
    [Description("A moderator's decision to close a report, including the reason and date.")]
    [DisplayName("Report decision")]
    public class AccusationClosure : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<IReport> Report { get; }
        public BurcatIdentifier<Member> ClosedBy { get; }
        public string Motive { get; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateDateEqualOrUnderNow))]
        public DateTime ClosedIn { get; }

        public AccusationClosure(BurcatIdentifier<IReport> report, BurcatIdentifier<Member> closedBy, string motive, DateTime? closedIn) { Report = report; ClosedBy = closedBy; Motive = motive; ClosedIn = closedIn ?? DateTime.Now; }

        [AtomicAction]
        public SortedListSet<AccusationBan> GetBans() => (SortedListSet<AccusationBan>)[.. from b in InterfaceOptions.Provider.Get<AccusationBan>() where b.Closure == this select b];

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0
                && member is BurcatIdentifier<Member> memberID
                && (DevOps.GetGrade(memberID) & DevOpsGrade.Moderator) == DevOpsGrade.Moderator
                && ((operation & Burcat.API.Development.OpeartionLevel.Create) == 0 || ClosedBy == member);


        public override object?[] GetBurcatConstructionValues() => [Report, ClosedBy, Motive, ClosedIn];
    }
}

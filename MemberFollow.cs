using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("e4d6606a-59c7-444d-8742-ed6b20230cc6")]
    [BurcatUnique(nameof(From), nameof(To))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A member's choice to follow another member's activity.")]
    [DisplayName("Member follow")]
    public class MemberFollow : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> From { get; }
        public BurcatIdentifier<Member> To { get; }

        public MemberFollow(BurcatIdentifier<Member> from, BurcatIdentifier<Member> to) { From = from; To = to; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0 && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || (member is not null && From == member));


        public override object?[] GetBurcatConstructionValues() => [From, To];
    }
}

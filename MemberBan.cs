using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("cd6b4144-c132-4945-a890-68307486a4d9")]
    [BurcatUnique(nameof(From), nameof(To))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A member's choice to block another member.")]
    [DisplayName("Member block")]
    public class MemberBan : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> From { get; }
        public BurcatIdentifier<Member> To { get; }

        public MemberBan(BurcatIdentifier<Member> from, BurcatIdentifier<Member> to) { From = from; To = to; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0 && member is not null && From == member;


        public override object?[] GetBurcatConstructionValues() => [From, To];
    }
}

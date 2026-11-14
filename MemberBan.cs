using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("cd6b4144-c132-4945-a890-68307486a4d9")]
    [BurcatUnique(nameof(From), nameof(To))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("A member's choice to block another member.")]
    public class MemberBan : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> From { get; }
        public BurcatIdentifier<Member> To { get; }

        public MemberBan(BurcatIdentifier<Member> from, BurcatIdentifier<Member> to) { From = from; To = to; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => ShouldModify(member);
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && From == member;

        public override object?[] GetBurcatConstructionValues() => [From, To];
    }
}

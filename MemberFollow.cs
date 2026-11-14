using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("e4d6606a-59c7-444d-8742-ed6b20230cc6")]
    [BurcatUnique(nameof(From), nameof(To))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("A member's choice to follow another member's activity.")]
    public class MemberFollow : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> From { get; }
        public BurcatIdentifier<Member> To { get; }

        public MemberFollow(BurcatIdentifier<Member> from, BurcatIdentifier<Member> to) { From = from; To = to; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && From == member;

        public override object?[] GetBurcatConstructionValues() => [From, To];
    }
}

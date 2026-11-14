using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;

using System.ComponentModel;

namespace Burcat.API.Development
{
    [BurcatIdentity("1147150e-a57b-4317-b389-3efa6f5ff3fd")]
    [BurcatUnique(nameof(Owner), nameof(Permission))]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidatePermissionGrantPermission))]
    [Description("Your approval for an application to access specific information or features.")]
    public class PermissionGrant : BurcatObject, IInterfaceObject
    {
        /// <summary>Checks the member's grant to this application for the object's class and CRUD operation. Zero denotes selection.</summary>
        [NotBurcatInvokable]
        public static bool HasGrant(BurcatIdentifier<Application> application, BurcatIdentifier<Member> member, IInterfaceObject target, PermissionLevel operation)
        {
            if (!InterfaceOptions.IsApplicationPermissionAllowed(target.GetType(), operation)) return false;
            Guid classID = BurcatChat.GetClassIdentity(target);
            return (from grant in InterfaceOptions.Provider.Get<PermissionGrant>()
                    join permission in InterfaceOptions.Provider.Get<Permission>() on (Guid)grant.Permission equals permission.Identifier
                    where grant.Owner == member && permission.Application == application && permission.InterfaceClassID == classID
                        && (permission.PermissionLevel & operation) == operation
                    select true).Any();
        }

        public BurcatIdentifier<Member> Owner { get; }
        public BurcatIdentifier<Permission> Permission { get; set; }

        public PermissionGrant(BurcatIdentifier<Member> owner, BurcatIdentifier<Permission> permission) { Owner = owner; Permission = permission; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => ShouldModify(member);
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && Owner == member;

        public override object?[] GetBurcatConstructionValues() => [Owner, Permission];
    }
}

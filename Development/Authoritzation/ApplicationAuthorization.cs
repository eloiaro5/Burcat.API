using BurcatProtocol;
using BurcatProtocol.Annotations;
using System.Reflection;

namespace Burcat.API.Development
{
    /// <summary>Checks application permission limits and member grants.</summary>
    public static class ApplicationAuthorization
    {
        /// <summary>Determines whether an application may request an operation on the class.</summary>
        [NotBurcatInvokable]
        public static bool IsAllowed(Type type, OpeartionLevel operation)
        {
            ArgumentNullException.ThrowIfNull(type);
            BurcatPermissionAttribute? attribute = type.GetCustomAttribute<BurcatPermissionAttribute>(inherit: true);
            return (operation & ~OpeartionLevel.All) == 0 && attribute is not null
                && (attribute.Permissions & ~OpeartionLevel.All) == 0 && (attribute.Permissions & operation) == operation;
        }

        /// <summary>Determines whether the member granted the application the operation on the target's class.</summary>
        [NotBurcatInvokable]
        public static bool HasGrant(BurcatIdentifier<Application> application, BurcatIdentifier<Member> member, IInterfaceObject target, OpeartionLevel operation)
        {
            if (!IsAllowed(target.GetType(), operation)) return false;
            Guid classID = BurcatChat.GetClassIdentity(target);
            return (from grant in InterfaceOptions.Provider.Get<PermissionGrant>()
                    join permission in InterfaceOptions.Provider.Get<Permission>() on (Guid)grant.Permission equals permission.Identifier
                    where grant.Owner == member && permission.Application == application && permission.InterfaceClassID == classID
                        && (permission.PermissionLevel & operation) == operation
                    select true).Any();
        }
    }
}

using BurcatProtocol;
using BurcatProtocol.Annotations;
using System.Reflection;

namespace Burcat.API.Development
{
    /// <summary>Combines member permissions, application permission limits and grants for a request.</summary>
    public static class Authorization
    {
        /// <summary>Checks whether the class permits an external application to request the operation.</summary>
        [NotBurcatInvokable]
        public static bool IsApplicationPermissionAllowed(Type type, OpeartionLevel operation)
            => ApplicationAuthorization.IsAllowed(type, operation);

        /// <summary>Checks whether a member granted the application the requested operation on the target's class.</summary>
        [NotBurcatInvokable]
        public static bool HasGrant(BurcatIdentifier<Application> application, BurcatIdentifier<Member> member, IInterfaceObject target, OpeartionLevel operation)
            => ApplicationAuthorization.HasGrant(application, member, target, operation);

        /// <summary>Checks an object's member-level rules and the authenticated application's permissions.</summary>
        [NotBurcatInvokable]
        public static bool IsAllowed(IInterfaceObject target, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member, bool trusted)
        {
            ArgumentNullException.ThrowIfNull(target);
            if ((operation & ~OpeartionLevel.All) != 0) return false;
            if (trusted) return target.SetUp(operation, member);
            if (application is null || !IsApplicationPermissionAllowed(target.GetType(), operation)) return false;
            if (target.SetUp(operation, null)) return true;
            return member is BurcatIdentifier<Member> memberID && target.SetUp(operation, memberID)
                && HasGrant(new(application.Identifier), memberID, target, operation);
        }

        /// <summary>Checks a specialized domain permission against the same application limits and grants.</summary>
        [NotBurcatInvokable]
        public static bool IsAllowed(IInterfaceObject target, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member, bool trusted, Func<BurcatIdentifier<Member>?, bool> memberPermission)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(memberPermission);
            if (!trusted && (application is null || !IsApplicationPermissionAllowed(target.GetType(), operation))) return false;
            if (memberPermission(null)) return true;
            return member is BurcatIdentifier<Member> memberID && memberPermission(memberID)
                && (trusted || HasGrant(new(application!.Identifier), memberID, target, operation));
        }

        /// <summary>Checks the Modify grant and the separate member permission for clearing message content.</summary>
        [NotBurcatInvokable]
        public static bool CanDeleteMessageContent(Media.IMessage message, Application? application, BurcatIdentifier<Member>? member, bool trusted)
            => ActionAuthorization.CanDeleteMessageContent(message, application, member, trusted);

        /// <summary>Checks whether an action candidate may run in the current request or internal rollback.</summary>
        [NotBurcatInvokable]
        public static bool CanExecuteAction(MethodInfo? method, IBurcatObject? submitted, Application? application, BurcatIdentifier<Member>? member, bool trusted, bool hasRequest, bool isRollback, Func<IInterfaceObject, IInterfaceObject?> resolvePersisted)
            => ActionAuthorization.CanExecute(method, submitted, application, member, trusted, hasRequest, isRollback, resolvePersisted);
    }
}

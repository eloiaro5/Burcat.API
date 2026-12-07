using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Cache;
using BurcatProtocol.Transactions;
using System.Reflection;

namespace Burcat.API.Development
{
    /// <summary>Authorizes action invocation and special content-removal operations.</summary>
    public static class ActionAuthorization
    {
        private static int Registered;

        /// <summary>The authenticated context for the current provider request, restored when that request ends.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<ActionAuthorizationRequest?> CurrentRequest { get; } = new();

        /// <summary>Registers the cache action-permission handler once for the lifetime of the process.</summary>
        [NotBurcatInvokable]
        public static void Register()
        {
            if (Interlocked.Exchange(ref Registered, 1) == 0)
                BurcatCache.AtExecutingAction += AuthorizeAction;
        }

        private static void AuthorizeAction(object? sender, AtExecutingActionEventArgs args)
        {
            ActionAuthorizationRequest? request = CurrentRequest.Value;
            if (!CanExecute(args.CalledAction, args.TargetObject, request?.Application, request?.Member,
                request?.Trusted ?? false, request is not null, RollbackCache.IsExecutingRollback,
                request?.ResolvePersisted ?? (_ => null)))
                args.CalledAction = null;
        }

        /// <summary>Checks the Modify grant and separate member permission for clearing message content.</summary>
        [NotBurcatInvokable]
        public static bool CanDeleteMessageContent(IMessage message, Application? application, BurcatIdentifier<Member>? member, bool trusted)
            => Authorization.IsAllowed(message, OpeartionLevel.SelectOnly, application, member, trusted)
                && Authorization.IsAllowed(message, OpeartionLevel.Modify, application, member, trusted, actor => MessageDeletion.CanDeleteContent(message, actor));

        /// <summary>Determines whether an action candidate may run in the request or an internal rollback.</summary>
        [NotBurcatInvokable]
        public static bool CanExecute(MethodInfo? method, IBurcatObject? submitted, Application? application, BurcatIdentifier<Member>? member, bool trusted, bool hasRequest, bool isRollback, Func<IInterfaceObject, IInterfaceObject?> resolvePersisted)
        {
            ArgumentNullException.ThrowIfNull(resolvePersisted);
            if (method is null || method.IsStatic || isRollback) return true;
            if (!hasRequest) return false;
            if (submitted is BeginTransactionChart or CommitTransactionChart or RollbackTransactionChart
                && method.Name == nameof(BurcatChart.Acknowledge) && method.GetParameters().Length == 0
                && method.DeclaringType is Type declaringType && typeof(BurcatChart).IsAssignableFrom(declaringType)
                && declaringType.IsInstanceOfType(submitted)) return true;
            BurcatPermissionAttribute? attribute = method.GetCustomAttribute<BurcatPermissionAttribute>(inherit: true);
            if (attribute is null) return trusted;
            if (submitted is not IInterfaceObject && attribute.Permissions == OpeartionLevel.SelectOnly
                && attribute.ReadOnlyService) return true;
            if (submitted is not IInterfaceObject candidate) return false;
            IInterfaceObject target = resolvePersisted(candidate) ?? candidate;
            if (target is IMessage message && method.Name == nameof(IMessage.Delete) && method.GetParameters().Length == 0)
                return attribute.Permissions == OpeartionLevel.Modify && CanDeleteMessageContent(message, application, member, trusted);
            return Authorization.IsAllowed(target, attribute.Permissions, application, member, trusted);
        }
    }

    /// <summary>Authenticated identity and persisted-object resolver for an action request.</summary>
    public sealed record ActionAuthorizationRequest(Application? Application, BurcatIdentifier<Member>? Member, bool Trusted,
        Func<IInterfaceObject, IInterfaceObject?> ResolvePersisted);
}

using BurcatProtocol;
using BurcatProtocol.Annotations;
using Burcat.API.Media;
using Burcat.API.Development;
using System.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text;

namespace Burcat.API
{
    public interface IBurcatQueryProvider
    {
        /// <summary>Returns a query for a concrete or abstract entity class.</summary>
        /// <typeparam name="T">An entity class implementing <see cref="IInterfaceObject"/>. Interface type arguments are not supported.</typeparam>
        /// <exception cref="ArgumentException"><typeparamref name="T"/> is an interface.</exception>
        /// <remarks>Query each implementing class separately when working with a polymorphic interface.</remarks>
        IQueryable<T> Get<T>() where T : class, IInterfaceObject;
    }

    [BurcatIdentity("d6c84fbc-10b8-49ec-9eb4-e639223b8613")]
    public static class InterfaceOptions
    {
        /// <summary>Whether a class permits the requested application operation, including inherited declarations.</summary>
        [NotBurcatInvokable]
        public static bool IsApplicationPermissionAllowed(Type type, PermissionLevel operation)
        {
            const PermissionLevel all = PermissionLevel.Create | PermissionLevel.Modify | PermissionLevel.Delete;
            BurcatPermissionAttribute? attribute = type.GetCustomAttribute<BurcatPermissionAttribute>(inherit: true);
            return (operation & ~all) == 0 && attribute is not null && (attribute.Permissions & ~all) == 0
                && (attribute.Permissions & operation) == operation;
        }

        /// <summary>Combines a domain permission with the authenticated application's class cap and member grant.</summary>
        [NotBurcatInvokable]
        public static bool Authorize(IInterfaceObject target, Application? application, bool trusted, BurcatIdentifier<Member>? member, PermissionLevel operation, Func<BurcatIdentifier<Member>?, bool> allowed)
        {
            if (!trusted && (application is null || !IsApplicationPermissionAllowed(target.GetType(), operation))) return false;
            if (allowed(null)) return true;
            if (member is not BurcatIdentifier<Member> memberID || !allowed(memberID)) return false;
            return trusted || PermissionGrant.HasGrant(new(application!.Identifier), memberID, target, operation);
        }
        /// <summary>The stable package identity shared by this API's protocol headers.</summary>
        [NotBurcatInvokable]
        public static Guid PackageID { get; } = new("857db356-c68c-4e30-8867-c834236501be");

        public static T? TryFind<T>(BurcatIdentifier<T> identifier) where T : class, IInterfaceObject => (from o in Provider.Get<T>() where o.Identifier == (Guid)identifier select o).FirstOrDefault();
        public static T Find<T>(BurcatIdentifier<T> identifier) where T : class, IInterfaceObject => (from o in Provider.Get<T>() where o.Identifier == (Guid)identifier select o).First();

        public static IEnumerable<FE> FindMany<PE, FE>(BurcatIdentifier<PE> primaryIdentifier, Expression<Func<FE, BurcatIdentifier<PE>>> primaryIdentifierSelector) where PE : class, IInterfaceObject where FE : class, IInterfaceObject
        {
            var body = Expression.Convert(primaryIdentifierSelector.Body, typeof(Guid));
            var lambda = Expression.Lambda<Func<FE, Guid>>(body, primaryIdentifierSelector.Parameters);
            IBurcatQueryProvider provider = Provider;
            return [.. provider.Get<PE>().Where(o1 => o1.Identifier == (Guid)primaryIdentifier).Join(provider.Get<FE>(), o1 => o1.Identifier, lambda, (o1, o2) => o2)];
        }
        public static BurcatList<FE> FindMany<PE, FE>(BurcatIdentifier<PE> primaryIdentifier, string primaryIdentifierSelector) where PE : class, IInterfaceObject where FE : class, IInterfaceObject
        {
            var target = Expression.Parameter(typeof(FE), "target");
            var property = Expression.Property(target, primaryIdentifierSelector);
            var lambda = Expression.Lambda<Func<FE, BurcatIdentifier<PE>>>(property, target);
            return [.. FindMany(primaryIdentifier, lambda)];
        }

        private static IBurcatQueryProvider _provider = new EmptyBurcatProvider();
        public static AsyncLocal<IBurcatQueryProvider?> LocalProvider { get; } = new();
        /// <summary>The authenticated session for the current provider invocation, restored when the invocation completes.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<Session?> LocalSession { get; } = new();
        /// <summary>The authenticated application for the current provider invocation, restored when the invocation completes.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<Burcat.API.Development.Application?> LocalApplication { get; } = new();
        /// <summary>Whether the current provider invocation uses Burcat's trusted application identity.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<bool> LocalTrustedApplication { get; } = new();
        public static IBurcatQueryProvider Provider
        {
            get => LocalProvider.Value ?? _provider;
            set => _provider = value;
        }
    }

    internal sealed class EmptyBurcatProvider : IBurcatQueryProvider
    {
        IQueryable<T> IBurcatQueryProvider.Get<T>() where T : class
        {
            if (typeof(T).IsInterface) throw new ArgumentException($"{typeof(T).Name} must be a concrete or abstract entity class.");
            return Enumerable.Empty<T>().AsQueryable();
        }
    }
}

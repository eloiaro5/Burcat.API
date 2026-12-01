using BurcatProtocol;
using System.Linq.Expressions;

namespace Burcat.API
{
    /// <summary>Looks up API entities using the current query provider.</summary>
    public static partial class InterfaceLookup
    {
        /// <summary>Finds an entity by identifier, or returns null if it does not exist.</summary>
        public static T? TryFind<T>(BurcatIdentifier<T> identifier) where T : class, IInterfaceObject => (from o in InterfaceOptions.Provider.Get<T>() where o.Identifier == (Guid)identifier select o).FirstOrDefault();

        /// <summary>Finds an entity by identifier, throwing if it does not exist.</summary>
        public static T Find<T>(BurcatIdentifier<T> identifier) where T : class, IInterfaceObject => (from o in InterfaceOptions.Provider.Get<T>() where o.Identifier == (Guid)identifier select o).First();

        /// <summary>Finds entities whose selected identifier refers to an existing primary entity.</summary>
        public static IEnumerable<FE> FindMany<PE, FE>(BurcatIdentifier<PE> primaryIdentifier, Expression<Func<FE, BurcatIdentifier<PE>>> primaryIdentifierSelector) where PE : class, IInterfaceObject where FE : class, IInterfaceObject
        {
            var body = Expression.Convert(primaryIdentifierSelector.Body, typeof(Guid));
            var lambda = Expression.Lambda<Func<FE, Guid>>(body, primaryIdentifierSelector.Parameters);
            IBurcatQueryProvider provider = InterfaceOptions.Provider;
            return [.. provider.Get<PE>().Where(o1 => o1.Identifier == (Guid)primaryIdentifier).Join(provider.Get<FE>(), o1 => o1.Identifier, lambda, (o1, o2) => o2)];
        }

        /// <summary>Finds entities by the name of their primary entity identifier property.</summary>
        public static BurcatList<FE> FindMany<PE, FE>(BurcatIdentifier<PE> primaryIdentifier, string primaryIdentifierSelector) where PE : class, IInterfaceObject where FE : class, IInterfaceObject
        {
            var target = Expression.Parameter(typeof(FE), "target");
            var property = Expression.Property(target, primaryIdentifierSelector);
            var lambda = Expression.Lambda<Func<FE, BurcatIdentifier<PE>>>(property, target);
            return [.. FindMany(primaryIdentifier, lambda)];
        }
    }
}

using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Collections;
using System.Reflection;

namespace Burcat.API.Development
{
    /// <summary>Authorizes action results and filters protected protocol collections.</summary>
    public static class ResponseAuthorization
    {
        /// <summary>Rejects or removes values the request cannot select.</summary>
        [NotBurcatInvokable]
        public static ActionResult Authorize(ActionResult result, Application? application, BurcatIdentifier<Member>? member, bool trusted)
        {
            ArgumentNullException.ThrowIfNull(result);
            if (!result.SuccessfulExecution || result.Value is null) return result;
            if (result.Value is IInterfaceObject value)
                return Authorization.IsAllowed(value, OpeartionLevel.SelectOnly, application, member, trusted)
                    ? result : ActionResult.Thrown(new InvalidPermissionException());

            Type collectionType = result.Value.GetType();
            Type[] elementTypes = [.. collectionType.GetInterfaces()
                .Where(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>))
                .Select(type => type.GetGenericArguments()[0]).Distinct()];
            if (elementTypes.Length == 0) return result;
            if (elementTypes.Length != 1) throw new InvalidOperationException("A response collection has ambiguous element types.");
            Type elementType = elementTypes[0];
            bool protectedElements = typeof(IInterfaceObject).IsAssignableFrom(elementType);
            if (!protectedElements && elementType.IsInterface && result.Value is global::System.Collections.IEnumerable sequence)
                protectedElements = sequence.Cast<object?>().Any(item => item is IInterfaceObject);
            if (!protectedElements) return result;

            if (!collectionType.IsGenericType || (collectionType.GetGenericTypeDefinition() != typeof(BurcatList<>)
                && collectionType.GetGenericTypeDefinition() != typeof(ListSet<>)
                && collectionType.GetGenericTypeDefinition() != typeof(SortedListSet<>)))
                throw new InvalidOperationException($"The protected response collection type {collectionType.Name} cannot be filtered safely.");

            MethodInfo predicateFactory = typeof(ResponseAuthorization).GetMethod(nameof(CreatePredicate), BindingFlags.NonPublic | BindingFlags.Static)!.MakeGenericMethod(elementType);
            object predicate = predicateFactory.Invoke(null, [application, member, trusted])!;
            MethodInfo filter = collectionType.GetMethod("Filter", [typeof(Func<,>).MakeGenericType(elementType, typeof(bool))])
                ?? throw new InvalidOperationException("The protected response collection does not support filtering.");
            IBurcatObject filtered = (IBurcatObject)(filter.Invoke(result.Value, [predicate])
                ?? throw new InvalidOperationException("Filtering returned no collection."));
            return new(filtered);
        }

        private static Func<T, bool> CreatePredicate<T>(Application? application, BurcatIdentifier<Member>? member, bool trusted)
            => item => item is not IInterfaceObject target || Authorization.IsAllowed(target, OpeartionLevel.SelectOnly, application, member, trusted);
    }
}

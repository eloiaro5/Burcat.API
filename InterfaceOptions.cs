using BurcatProtocol;
using BurcatProtocol.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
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
        /// <summary>The stable package identity shared by this API's protocol headers.</summary>
        [NotBurcatInvokable]
        public static Guid PackageID { get; } = new("857db356-c68c-4e30-8867-c834236501be");

        public static AsyncLocal<IBurcatQueryProvider?> LocalProvider { get; } = new();
        /// <summary>The authenticated session for the current provider invocation, restored when the invocation completes.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<Session?> LocalSession { get; } = new();
        /// <summary>The authenticated application for the current provider invocation, restored when the invocation completes.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<Burcat.API.Development.Application?> LocalApplication { get; } = new();
        /// <summary>Whether the current provider invocation uses Burcat's trusted application identity.</summary>
        [NotBurcatInvokable]
        public static AsyncLocal<bool> RootApplication { get; } = new();

        private static IBurcatQueryProvider _provider = new EmptyBurcatProvider();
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

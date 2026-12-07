using BurcatProtocol;
using BurcatProtocol.Annotations;
using Burcat.API.Development;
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

        /// <summary>Registers the protocol translations for Burcat API enumeration values.</summary>
        /// <remarks>Call after loading the protocol's default translations and before exchanging API objects.</remarks>
        [NotBurcatInvokable]
        public static void AddBurcatTranslations()
        {
            BurcatTranslator.Add<OpeartionLevel>(new Guid("3b792e95-21e4-40f4-9332-4e8869dd62cb"));
            BurcatTranslator.Add<LanguagePoliteness>(new Guid("af700ecb-d1bf-4444-b208-4dd11b839147"));
            BurcatTranslator.Add<RacismPoliteness>(new Guid("9682bf8f-e6c8-4774-88e0-ad1ac6e4a6f7"));
            BurcatTranslator.Add<SexualityPoliteness>(new Guid("437f77b6-7da1-43d6-a883-ef10402e5428"));
            BurcatTranslator.Add<ViolencePoliteness>(new Guid("15b4d9da-877e-4af8-ae2d-f5521e16e285"));
            BurcatTranslator.Add<SubstanceUsePoliteness>(new Guid("2785f52a-48d0-4aec-8c7c-6381ea97cf15"));
            BurcatTranslator.Add<GamblingPoliteness>(new Guid("efcbf76f-985e-471f-9435-a5dba5a7f88f"));
            BurcatTranslator.Add<DisturbingThemesPoliteness>(new Guid("ec442cda-a779-461d-914a-a97f3ab24a61"));
        }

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

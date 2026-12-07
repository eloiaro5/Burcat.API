using System;

namespace Burcat.API.Development
{
    /// <summary>Declares the maximum application permissions for a class or the permissions required by an action.</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
    public sealed class BurcatPermissionAttribute(OpeartionLevel permissions) : Attribute
    {
        /// <summary>The allowed or required operation flags. Selection is included in every level.</summary>
        public OpeartionLevel Permissions { get; } = permissions;

        /// <summary>Allows a SelectOnly action on a service outside IInterfaceObject; the service is responsible for protecting its returned data.</summary>
        /// <remarks>This declaration does not enforce that the method has no side effects.</remarks>
        public bool ReadOnlyService { get; set; }
    }
}

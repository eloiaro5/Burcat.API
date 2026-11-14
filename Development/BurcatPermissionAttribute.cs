using System;

namespace Burcat.API.Development
{
    /// <summary>Declares the maximum application permissions for a class or the permissions required by an action.</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
    public sealed class BurcatPermissionAttribute(PermissionLevel permissions) : Attribute
    {
        /// <summary>The allowed or required operation flags. Selection is included in every level.</summary>
        public PermissionLevel Permissions { get; } = permissions;
    }
}

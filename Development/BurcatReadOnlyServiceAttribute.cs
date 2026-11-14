using System;

namespace Burcat.API.Development
{
    /// <summary>Marks a read-only service action whose implementation authorizes its returned data.</summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class BurcatReadOnlyServiceAttribute : Attribute { }
}

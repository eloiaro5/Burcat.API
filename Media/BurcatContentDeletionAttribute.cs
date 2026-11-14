using System;

namespace Burcat.API.Media
{
    /// <summary>Marks a Delete-granted action that clears message content without deleting the entity.</summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class BurcatContentDeletionAttribute : Attribute { }
}

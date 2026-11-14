using System;

namespace Burcat.API.Media
{
    /// <summary>Marks removal of a media file, including removal as part of an authorized message-deletion saga.</summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class BurcatMediaDeletionAttribute : Attribute { }
}

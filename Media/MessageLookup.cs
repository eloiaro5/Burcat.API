using BurcatProtocol;
using BurcatProtocol.Annotations;

namespace Burcat.API.Media;

/// <summary>Resolves messages across their concrete storage types.</summary>
[BurcatIdentity("e248e241-6d4e-4c70-aab8-1e3159fbacb0")]
public static class MessageLookup
{
    /// <summary>Finds a message, or returns null when it does not exist.</summary>
    public static IMessage? TryFindMessage(Guid identifier)
        => InterfaceOptions.TryFind(new BurcatIdentifier<CommentMessage>(identifier)) as IMessage
            ?? Queries.TryFind(InterfaceOptions.Provider, identifier);

    /// <summary>Finds a message or throws when it does not exist.</summary>
    public static IMessage FindMessage(BurcatIdentifier<IMessage> identifier)
        => TryFindMessage(identifier.Value) ?? throw new InvalidOperationException("The referenced message does not exist.");
}

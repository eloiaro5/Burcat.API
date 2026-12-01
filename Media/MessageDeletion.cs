using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API.Media
{
    [BurcatIdentity("e53065c7-8839-4844-b32e-aa747c5da38c")]
    [BurcatUnique(nameof(Message))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A record of who requested a message's removal and when.")]
    [DisplayName("Message removal record")]
    public class MessageDeletion : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> Requester { get; }
        public BurcatIdentifier<IMessage> Message { get; }
        public DateTime DeletionDate { get; }

        public MessageDeletion(BurcatIdentifier<Member> requester, BurcatIdentifier<IMessage> message) { Requester = requester; Message = message; DeletionDate = DateTime.Now; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
        {
            if ((operation & ~Burcat.API.Development.OpeartionLevel.All) != 0) return false;
            if (operation == Burcat.API.Development.OpeartionLevel.SelectOnly) return true;
            if (member is null || Requester != member) return false;
            IMessage? message = Burcat.API.Media.InterfaceLookup.TryFindMessage(Message.Value);
            return message is not null && CanDeleteContent(message, member);
        }

        /// <summary>Determines whether a member may remove a message's content while retaining its entity.</summary>
        [NotBurcatInvokable]
        public static bool CanDeleteContent(IMessage message, BurcatIdentifier<Member>? member)
        {
            if (member is null) return false;
            if (Burcat.API.Development.DevOps.HasGrade(member, Burcat.API.Development.DevOpsGrade.Moderator)) return true;
            if (message.Owner == member) return true;
            if (message is not IPost post) return false;
            if (Burcat.API.InterfaceLookup.Find(post.Faction).Owner == member) return true;

            return (from membership in InterfaceOptions.Provider.Get<FactionMembership>()
                 join role in InterfaceOptions.Provider.Get<FactionRole>() on (Guid?)membership.Role equals role.Identifier
                 where membership.Member == member && membership.Faction == post.Faction && role.Faction == post.Faction && role.CanManagePosts
                 select true).Any();
        }

        public override object?[] GetBurcatConstructionValues() => [Requester, Message];
    }
}

using BurcatProtocol;
using BurcatProtocol.Annotations;

namespace Burcat.API.Media
{
    /// <summary>Authorizes file removal for a media creator or an authorized message deletion.</summary>
    public static class MediaFileAuthorization
    {
        /// <summary>Checks whether the actor owns the media or may remove a message referencing it.</summary>
        [NotBurcatInvokable]
        public static bool CanDelete(IInterfaceObject media, BurcatIdentifier<Member>? member)
        {
            if (member is null) return false;
            Guid id = media.Identifier;
            IEnumerable<IMessage> messages = media switch
            {
                Image => InterfaceOptions.Provider.Get<CommentMessage>().Where(comment => comment.Image != (BurcatIdentifier<Image>?)null && (Guid)comment.Image == id).AsEnumerable().Cast<IMessage>()
                    .Concat(InterfaceOptions.Provider.Get<PostImage>().Where(post => post.Image != (BurcatIdentifier<Image>?)null && (Guid)post.Image == id)),
                Video => InterfaceOptions.Provider.Get<CommentMessage>().Where(comment => comment.Video != (BurcatIdentifier<Video>?)null && (Guid)comment.Video == id).AsEnumerable(),
                _ => []
            };
            List<IMessage> referencedMessages = [.. messages];
            if (referencedMessages.Any(message => InterfaceOptions.Find(message.Owner).IsUnderInvestigation)) return false;
            if (media is Image image && image.Creator == member && !InterfaceOptions.Find(image.Creator).IsUnderInvestigation
                || media is Video video && video.Creator == member && !InterfaceOptions.Find(video.Creator).IsUnderInvestigation) return true;
            foreach (IMessage message in referencedMessages)
                if (InterfaceOptions.Provider.Get<MessageDeletion>().Any(deletion => (Guid)deletion.Message == message.Identifier && deletion.Requester == member)
                    && MessageDeletion.CanDeleteContent(message, member)) return true;
            return false;
        }
    }
}

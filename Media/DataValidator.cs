﻿using Burcat.API.Media;
using Burcat.API.Moderation;
using BurcatProtocol;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace Burcat.API
{
    public static partial class DataValidator
    {
        /// <summary>Protects media belonging to an investigated creator or referenced by an investigated member's message.</summary>
        public static ValidationResult? ValidateMediaFileDeletion(IInterfaceObject media)
        {
            BurcatIdentifier<Member> creator;
            IEnumerable<IMessage> messages;
            Guid id = media.Identifier;
            switch (media)
            {
                case Image image:
                    creator = image.Creator;
                    messages = InterfaceOptions.Provider.Get<CommentMessage>().Where(comment => comment.Image != (BurcatIdentifier<Image>?)null && (Guid)comment.Image == id).AsEnumerable().Cast<IMessage>()
                        .Concat(InterfaceOptions.Provider.Get<PostImage>().Where(post => post.Image != (BurcatIdentifier<Image>?)null && (Guid)post.Image == id));
                    break;
                case Video video:
                    creator = video.Creator;
                    messages = InterfaceOptions.Provider.Get<CommentMessage>().Where(comment => comment.Video != (BurcatIdentifier<Video>?)null && (Guid)comment.Video == id).AsEnumerable();
                    break;
                default:
                    throw new ArgumentException("The object must be an image or video.", nameof(media));
            }
            return Burcat.API.InterfaceLookup.Find(creator).IsUnderInvestigation || messages.Any(message => Burcat.API.InterfaceLookup.Find(message.Owner).IsUnderInvestigation)
                ? new("Media cannot be removed while its creator or a member whose message references it is under investigation.")
                : ValidationResult.Success;
        }

        /// <summary>Requires a deletion record, an owner who is not under investigation, and removal of attached media files.</summary>
        public static ValidationResult? ValidateMessageDeletion(IMessage message)
        {
            if (Burcat.API.InterfaceLookup.Find(message.Owner).IsUnderInvestigation)
                return new("Message information cannot be deleted while its owner is under investigation.");

            if (!InterfaceOptions.Provider.Get<MessageDeletion>().Any(deletion => (Guid)deletion.Message == message.Identifier))
                return new("A message deletion record must exist before its information can be deleted.");

            return message switch
            {
                CommentMessage { Image: BurcatIdentifier<Image> image } when File.Exists(Path.Combine(Image.ImagesPath, $"{image.Value}.png"))
                    => new("The attached image must be removed before the comment information can be deleted."),
                CommentMessage { Video: BurcatIdentifier<Video> video } when File.Exists(Path.Combine(Video.VideosPath, $"{video.Value}.mp4"))
                    => new("The attached video must be removed before the comment information can be deleted."),
                PostImage { Image: BurcatIdentifier<Image> image } when File.Exists(Path.Combine(Image.ImagesPath, $"{image.Value}.png"))
                    => new("The image must be removed before the post information can be deleted."),
                _ => ValidationResult.Success
            };
        }

        public static ValidationResult? ValidateMessageComment(CommentMessage comment)
        {
            if (comment.ResponseTo is not null && comment.ResponseTo.Value.Value == comment.Identifier) return new("Cannot respond to the same message.");
            else if (comment.Image is not null && comment.Video is not null) return new("Cannot create a comment with an image and a video attached.");
            else if (comment.Image is BurcatIdentifier<Image> image && Burcat.API.InterfaceLookup.TryFind(image)?.Politeness != comment.Politeness) return new("Cannot create a comment where the comment and the image have distinct politenesses.");
            else if (comment.Video is BurcatIdentifier<Video> video && Burcat.API.InterfaceLookup.TryFind(video)?.Politeness != comment.Politeness) return new("Cannot create a comment where the comment and the video have distinct politenesses.");
            else return ValidationResult.Success;
        }
        public static ValidationResult? ValidateRepostPost(PostRepost post)
        {
            IPost target = Burcat.API.Media.InterfaceLookup.TryFind(InterfaceOptions.Provider, post.Post.Value) ?? throw new InvalidOperationException("The reposted post does not exist.");
            if (target.Politeness != post.Politeness) return new("The repost and the post reposted can't have distinct politenesses.");
            else return ValidationResult.Success;
        }
        public static ValidationResult? ValidateImagePost(PostImage post) => post.Image is BurcatIdentifier<Image> image
            ? Burcat.API.InterfaceLookup.Find(image).Politeness != post.Politeness ? new("The image and the post can't have distinct politenesses.") : ValidationResult.Success
            : ValidateDeletedPost(post);

        private static ValidationResult? ValidateDeletedPost(IPost post) => post.Title == " " && post.Message == " " && post.Tags is null
            ? ValidateMessageDeletion(post) : new("A post without its media or original post must have its content cleared.");
        public static ValidationResult? ValidatePostTags(string? tags)
        {
            if (tags is null) return ValidationResult.Success;
            else if (tags.Contains(' ')) return new("Tags cannot contain spaces.");
            else if (tags.Any(char.IsUpper)) return new("Tags must be in lower case.");
            else if (tags.Split(',').CountBy(t => t).Any(t => t.Value > 1)) return new("Tags cannot be repeated.");
            else return ValidationResult.Success;
        }

        public static ValidationResult? ValidateAdvertisementPost(MessageAdvertisement post) => post.MaximumPoliteness is not null &&
            (from p in InterfaceOptions.Provider.Get<Politeness>() where p == post.MaximumPoliteness select p).First()
            <
            Burcat.API.InterfaceLookup.Find((Burcat.API.Media.InterfaceLookup.TryFind(InterfaceOptions.Provider, post.Post.Value) ?? throw new InvalidOperationException("The advertised post does not exist.")).Politeness)
            ? new("The maximum politeness needs to be null or, equal or over the post polinteness.") : ValidationResult.Success;

        public static ValidationResult? ValidatePostReactionReaction(string reaction)
        {
            if (string.IsNullOrWhiteSpace(reaction)) return new("Can only react to messages with a single emote.");

            reaction = reaction.Trim();
            if (StringInfo.ParseCombiningCharacters(reaction).Length != 1) return new("Can only react to messages with a single emote.");

            bool hasEmoji = false;
            foreach (Rune rune in reaction.EnumerateRunes())
            {
                if (IsEmojiRune(rune))
                {
                    hasEmoji = true;
                    continue;
                }

                if (!IsEmojiSequenceRune(rune)) return new("Can only react to messages with a single emote.");
            }

            return hasEmoji ? ValidationResult.Success : new("Can only react to messages with a single emote.");
        }

        private static bool IsEmojiRune(Rune rune)
        {
            int value = rune.Value;
            return value is >= 0x1F000 and <= 0x1FAFF
                or >= 0x2600 and <= 0x27BF
                or >= 0x2300 and <= 0x23FF
                or 0x00A9
                or 0x00AE
                or 0x2122
                or 0x2139
                or 0x3030
                or 0x303D
                or 0x3297
                or 0x3299;
        }

        private static bool IsEmojiSequenceRune(Rune rune)
        {
            int value = rune.Value;
            return value is 0x200D
                or 0x20E3
                or 0xFE0E
                or 0xFE0F
                or >= 0x1F3FB and <= 0x1F3FF
                or >= '0' and <= '9'
                or '#'
                or '*';
        }
    }
}

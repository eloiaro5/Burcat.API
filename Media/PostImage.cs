using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;

using System.ComponentModel;

namespace Burcat.API.Media
{
    [BurcatIdentity("ba3bfef2-9340-4d7b-a3e3-eb36021fb26d")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateImagePost))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A post that shares an image with a title, message, and tags.")]
    [DisplayName("Image post")]
    public class PostImage : BurcatObject, IPost
    {
        public BurcatIdentifier<Member> Owner { get; }
        public BurcatIdentifier<Politeness> Politeness { get; }
        public BurcatIdentifier<Faction> Faction { get; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public BurcatIdentifier<Image>? Image { get; private set; }
        public string? Tags { get; set; }
        public DateTime PostDate { get; }

        /// <summary>Reconstructs an image post, allowing a cleared image reference after deletion.</summary>
        public PostImage(BurcatIdentifier<Member> owner, BurcatIdentifier<Image>? image, BurcatIdentifier<Politeness> politeness, BurcatIdentifier<Faction> faction, string title, string message, string? tags = null, DateTime postDate = default) { Owner = owner; Politeness = politeness; Faction = faction; Title = title; Message = message; Image = image; Tags = tags; PostDate = postDate == default ? DateTime.Now : postDate; }

        /// <inheritdoc />
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Modify)]
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateMessageDeletion))]
        public void Delete()
        {
            Title = " ";
            Message = " ";
            Tags = null;
            Image = null;
        }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify)) == 0
                && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || (member is BurcatIdentifier<Member> actor && Owner == actor
                    && ((operation & Burcat.API.Development.OpeartionLevel.Create) == 0 || Burcat.API.InterfaceLookup.Find(Faction).CanPost(actor))));


        public override object?[] GetBurcatConstructionValues() => [Owner, Image, Politeness, Faction, Title, Message, Tags, PostDate];
    }
}

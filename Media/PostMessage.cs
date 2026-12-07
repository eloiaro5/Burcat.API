using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;

using System.ComponentModel;

namespace Burcat.API.Media
{
    [BurcatIdentity("b0076bd1-c2b1-41f5-91ab-225e450ba3d0")]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A text post shared with a faction, with a title, message, and tags.")]
    [DisplayName("Text post")]
    public class PostMessage : BurcatObject, IPost
    {
        public BurcatIdentifier<Member> Owner { get; }
        public BurcatIdentifier<Politeness> Politeness { get; }
        public BurcatIdentifier<Faction> Faction { get; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public string? Tags { get; set; }
        public DateTime PostDate { get; }

        public PostMessage(BurcatIdentifier<Member> owner, BurcatIdentifier<Politeness> politeness, BurcatIdentifier<Faction> faction, string title, string message, string? tags = null, DateTime postDate = default) { Owner = owner; Politeness = politeness; Faction = faction ; Title = title; Message = message; Tags = tags; PostDate = postDate == default ? DateTime.Now : postDate; }

        /// <inheritdoc />
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Modify)]
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateMessageDeletion))]
        public void Delete()
        {
            Title = " ";
            Message = " ";
            Tags = null;
        }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify)) == 0
                && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || (member is BurcatIdentifier<Member> actor && Owner == actor
                    && ((operation & Burcat.API.Development.OpeartionLevel.Create) == 0 || Burcat.API.InterfaceLookup.Find(Faction).CanPost(actor))));


        public override object?[] GetBurcatConstructionValues() => [Owner, Politeness, Faction, Title, Message, Tags, PostDate];
    }
}

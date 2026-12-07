using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API.Media
{
    [BurcatIdentity("2ba6721c-c62f-40e7-a911-bdadcafe27ff")]
    [BurcatUnique(nameof(Member), nameof(Message))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A member's emoji reaction to a message or post.")]
    [DisplayName("Message reaction")]
    public class MessageReaction : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> Member { get; }
        public BurcatIdentifier<IMessage> Message { get; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidatePostReactionReaction))]
        public string Reaction { get; set; }

        public MessageReaction(BurcatIdentifier<Member> member, BurcatIdentifier<IMessage> message, string reaction) { Member = member; Message = message; Reaction = reaction; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0
                && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || (member is not null && Member == member));


        public override object?[] GetBurcatConstructionValues() => [Member, Message, Reaction];
    }
}

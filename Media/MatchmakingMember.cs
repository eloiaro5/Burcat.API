using BurcatProtocol;
using BurcatProtocol.Annotations;

using System.ComponentModel;

namespace Burcat.API.Media
{
    [BurcatIdentity("d27073a2-755b-43fc-9dd6-015077d269dc")]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("Includes or excludes a member from a promoted post's audience.")]
    [DisplayName("Promoted post member audience")]
    public class MatchmakingMember : BurcatObject, IMatchmaking
    {
        public BurcatIdentifier<Member> Member { get; }
        public BurcatIdentifier<MessageAdvertisement> Advertisement { get; }
        public bool IsInclusive { get; set; }

        BurcatIdentifier<IPublisher> IMatchmaking.Match => Member.Downcast<IPublisher>();

        public MatchmakingMember(BurcatIdentifier<Member> member, BurcatIdentifier<MessageAdvertisement> advertisement) { Member = member; Advertisement = advertisement; }
        public MatchmakingMember(BurcatIdentifier<Member> member, BurcatIdentifier<MessageAdvertisement> advertisement, bool isInclusive) : this(member, advertisement) { IsInclusive = isInclusive; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member) => false;


        internal static bool CanManageAdvertisement(BurcatIdentifier<MessageAdvertisement> advertisement, BurcatIdentifier<Member> member)
        {
            MessageAdvertisement? value = Burcat.API.InterfaceLookup.TryFind(advertisement);
            return value is not null && Burcat.API.Media.InterfaceLookup.Where(InterfaceOptions.Provider, post => post.Identifier == value.Post.Value && (Guid)post.Owner == member.Value).Any();
        }
        public override object?[] GetBurcatConstructionValues() => [Member, Advertisement];
    }
}

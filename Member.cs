using Burcat.API.Development;
using Burcat.API.Market;
using Burcat.API.Media;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Collections;
using BurcatProtocol.Transactions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using System.Text;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("b83de0f1-71b1-4fdc-9023-7605c87cc896")]
    [BurcatUnique(nameof(Email))]
    [BurcatUnique(nameof(Username))]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateMemberModeration))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
    [Description("A member's account, profile, preferences, and account status.")]
    [DisplayName("Member account")]
    public abstract class Member : BurcatObject, IInterfaceObject, IPublisher, IProfile, Burcat.API.Moderation.IReport.IReportable
    {
        [AtomicAction]
        public static Member? GetMember(string username) => (from a in InterfaceOptions.Provider.Get<Member>() where a.Email == username || a.Username == username select a).FirstOrDefault();

        [EmailAddress]
        public string Email { get; }
        [Length(4, 32)]
        public string Username { get; }
        public string? RealName { get; set; }
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateNullDateEqualOrUnderNow))]
        public DateTime? BirthDay { get; set; }
        [EmailAddress]
        public string? PublicEmail { get; set; }
        public decimal Lety { get; set; }
        public BurcatIdentifier<Politeness>? Tolerance { get; set; }

        public bool IsEmailVerified { get; protected set; }
        /// <summary>
        /// Identifies the user as potentially undesired, preserving additional information for proper investigation.
        /// </summary>
        public bool IsUnderInvestigation { get; protected set; }
        /// <summary>Prevents authentication and session creation while set.</summary>
        public bool IsBanned { get; protected set; }

        public bool IsRealNameConfidential { get; set; }
        public bool IsBirthDayConfidential { get; set; }

        public Member(string email, string username) { Email = email; Username = username; }

        public abstract void Register(string password);
        public abstract void VerifyEmail(string code);
        public abstract void UpdatePassword(string oldPassword, string newPassword);

        public abstract Session? Login(string password);
        public abstract void LogoutAllSessions();

        /// <summary>Changes investigation and ban status using an active moderator session. Banning revokes all sessions.</summary>
        [AtomicAction]
        public virtual void SetModerationStatus([BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateModeratorSession))] Session moderatorSession, bool underInvestigation, bool banned)
        {
            if (DataValidator.ValidateModeratorSession(moderatorSession) is ValidationResult error) throw new ValidationException(error.ErrorMessage);
            IsUnderInvestigation = underInvestigation;
            IsBanned = banned;
            if (banned) LogoutAllSessions();
        }

        /// <summary>Gets the follow relationship from this member to <paramref name="target" />, if one exists.</summary>
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public MemberFollow? GetFollow(BurcatIdentifier<Member> target) => InterfaceOptions.Provider.Get<MemberFollow>().FirstOrDefault(follow => follow.From == this && follow.To == target);

        /// <summary>Gets the ban relationship from this member to <paramref name="target" />, if one exists.</summary>
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public MemberBan? GetBan(BurcatIdentifier<Member> target) => InterfaceOptions.Provider.Get<MemberBan>().FirstOrDefault(ban => ban.From == this && ban.To == target);

        /// <summary>Determines whether this member follows <paramref name="target" />.</summary>
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public bool IsFollowing(BurcatIdentifier<Member> target) => GetFollow(target) is not null;

        /// <summary>Determines whether this member has banned <paramref name="target" />.</summary>
        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public bool HasBanned(BurcatIdentifier<Member> target)
        {
            if (InterfaceOptions.LocalSession.Value?.Owner.Value != Identifier)
                throw new UnauthorizedAccessException("Only the member can inspect their bans.");
            return GetBan(target) is not null;
        }

        /// <summary>Returns the authenticated member's content ratings, subject to response authorization.</summary>
        [AtomicAction]
        [BurcatPermission(OpeartionLevel.SelectOnly)]
        public BurcatList<Politeness> GetContentRatings()
        {
            if (InterfaceOptions.LocalSession.Value?.Owner.Value != Identifier)
                throw new UnauthorizedAccessException("Only the member can inspect their content ratings.");
            return [.. InterfaceOptions.Provider.Get<Politeness>().Where(value => (Guid)value.Owner == Identifier)];
        }

        /// <summary>Returns the authenticated member's owned factions, subject to response authorization.</summary>
        [AtomicAction]
        [BurcatPermission(OpeartionLevel.SelectOnly)]
        public BurcatList<Faction> GetOwnedFactions()
        {
            if (InterfaceOptions.LocalSession.Value?.Owner.Value != Identifier)
                throw new UnauthorizedAccessException("Only the member can inspect their owned factions.");
            return [.. InterfaceOptions.Provider.Get<Faction>().Where(value => (Guid)value.Owner == Identifier)];
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public Pseudonym? GetPseudonym(Politeness tolerance) => (
            from ps in InterfaceOptions.Provider.Get<Pseudonym>()
            join p in InterfaceOptions.Provider.Get<Politeness>() on (Guid)ps.Politeness equals p.Identifier
            where (Guid)ps.Owner == Identifier orderby p descending
            select new { Pseudonym = ps, Politeness = p}).AsEnumerable().FirstOrDefault(pseudonym => pseudonym.Politeness <= tolerance)?.Pseudonym;

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public Image? GetIcon(Politeness tolerance) => (
            from fi in InterfaceOptions.Provider.Get<MemberIconography>()
            join i in InterfaceOptions.Provider.Get<Image>() on (Guid)fi.Icon equals i.Identifier
            join p in InterfaceOptions.Provider.Get<Politeness>() on (Guid)i.Politeness equals p.Identifier
            where (Guid)fi.Owner == Identifier orderby p descending
            select new { Image = i, Politeness = p }).AsEnumerable().FirstOrDefault(pseudonym => pseudonym.Politeness <= tolerance)?.Image;

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public BurcatList<IPost> GetPosts()
        {
            Politeness tolerance = Tolerance is BurcatIdentifier<Politeness> tID ? InterfaceLookup.Find(tID) : Politeness.GetNewMaximum(this);
            return [.. GetPosts<PostMessage>(tolerance).Concat<IPost>(GetPosts<PostRepost>(tolerance)).Concat(GetPosts<PostImage>(tolerance)).Take(100)];
        }

        private IEnumerable<TPost> GetPosts<TPost>(Politeness tolerance) where TPost : BurcatObject, IPost
            => (from post in InterfaceOptions.Provider.Get<TPost>()
                join politeness in InterfaceOptions.Provider.Get<Politeness>() on (Guid)post.Politeness equals politeness.Identifier
                where (Guid)post.Owner != Identifier
                select new { Post = post, Politeness = politeness })
                .AsEnumerable().Where(value => value.Politeness <= tolerance).Select(value => value.Post);

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public ListSet<Faction> GetPostingFactions()
        {
            IBurcatQueryProvider provider = InterfaceOptions.Provider;
            IEnumerable<Faction> ownedFactions =
                from faction in provider.Get<Faction>()
                where faction.Owner == this
                select faction;

            IEnumerable<Faction> postableFactions =
                from membership in provider.Get<FactionMembership>()
                join role in provider.Get<FactionRole>() on (Guid?)membership.Role equals role.Identifier
                join faction in provider.Get<Faction>() on (Guid)membership.Faction equals faction.Identifier
                where membership.Member == this && role.Faction == membership.Faction
                select faction;

            return (ListSet<Faction>)[.. ownedFactions
                .Concat(postableFactions)
                .GroupBy(faction => faction.Identifier)
                .Select(group => group.First())
                .OrderBy(faction => faction.Name)];
        }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~(Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)) == 0
                && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || Identifier == member?.Value);


        public override object?[] GetBurcatConstructionValues() => [Email, Username];
    }
}

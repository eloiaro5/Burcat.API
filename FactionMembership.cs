using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("33e00867-4213-4102-94b6-916d8c940992")]
    [BurcatUnique(nameof(Faction), nameof(Member))]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateFactionRoleAssignment))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A member's place in a faction and their assigned role.")]
    [DisplayName("Faction membership")]
    public class FactionMembership : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Faction> Faction { get; }
        public BurcatIdentifier<Member> Member { get; }
        public BurcatIdentifier<FactionRole>? Role { get; set; }

        public FactionMembership(BurcatIdentifier<Faction> faction, BurcatIdentifier<Member> member, BurcatIdentifier<FactionRole>? role = null) { Faction = faction; Member = member; Role = role; }

        /// <summary>Returns whether the action is allowed or this membership's member owns the faction.</summary>
        /// <remarks>The faction is only looked up when <paramref name="action"/> is false.</remarks>
        [AtomicAction]
        public bool CanPerformAction(bool action) => action || InterfaceLookup.Find(Faction).Owner == Member;

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
        {
            if ((operation & ~Burcat.API.Development.OpeartionLevel.All) != 0) return false;
            if (operation == Burcat.API.Development.OpeartionLevel.SelectOnly) return true;
            if (member is null) return false;

            if ((operation & Burcat.API.Development.OpeartionLevel.Create) != 0
                && (Member != member || Role is not null || InterfaceOptions.Provider.Get<FactionBan>().Any(b => b.Faction == Faction && b.Member == Member))) return false;
            if ((operation & Burcat.API.Development.OpeartionLevel.Delete) != 0
                && Member != member && InterfaceLookup.Find(Faction).Owner != member
                && !(from m in InterfaceOptions.Provider.Get<FactionMembership>() join r in InterfaceOptions.Provider.Get<FactionRole>() on (Guid?)m.Role equals r.Identifier where m.Member == member && r.Faction == Faction && r.CanManageUsers == true select true).Any()) return false;
            if ((operation & Burcat.API.Development.OpeartionLevel.Modify) == 0) return true;

            Faction faction = InterfaceLookup.Find(Faction);
            if (faction.Owner == member) return true;
            FactionMembership? manager = faction.GetMembership(member.Value);
            FactionRole? managerRole = manager?.Role is BurcatIdentifier<FactionRole> managerRoleID ? InterfaceLookup.TryFind(managerRoleID) : null;
            if (managerRole is null || managerRole.Faction != Faction || !managerRole.CanManageRoles || faction.Owner == Member) return false;
            FactionMembership? current = InterfaceLookup.TryFind<FactionMembership>(this);
            if (current is null) return false;
            if (Role is BurcatIdentifier<FactionRole> destinationID)
            {
                FactionRole? destination = InterfaceLookup.TryFind(destinationID);
                if (destination is null || destination.Faction != Faction || destination.Level <= managerRole.Level) return false;
            }
            if (current.Role is not BurcatIdentifier<FactionRole> currentRoleID) return true;
            FactionRole? currentRole = InterfaceLookup.TryFind(currentRoleID);
            return currentRole is not null && currentRole.Faction == Faction && currentRole.Level > managerRole.Level;
        }

        public override object?[] GetBurcatConstructionValues() => [Faction, Member, Role];
    }
}

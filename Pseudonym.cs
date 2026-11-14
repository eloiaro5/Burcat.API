using BurcatProtocol;
using BurcatProtocol.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("182bae4c-157a-447f-9bc8-a2fa6e3816a4")]
    [BurcatUnique(nameof(Owner), nameof(Value))]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidatePseudonym))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("An alternative display name a member can show to other users.")]
    public class Pseudonym : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Member> Owner { get; }
        [Length(4, 32)]
        public string Value { get; set; }
        public BurcatIdentifier<Politeness> Politeness { get; set; }

        public Pseudonym(BurcatIdentifier<Member> owner, string value, BurcatIdentifier<Politeness> politeness) { Owner = owner; Value = value; Politeness = politeness; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => Owner == member;

        public override object?[] GetBurcatConstructionValues() => [Owner, Value, Politeness];
    }
}

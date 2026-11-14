using Burcat.API.Development;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;
using static System.Collections.Specialized.BitVector32;

using System.ComponentModel;

namespace Burcat.API.System
{
    [BurcatIdentity("860d6c84-e3ba-412e-a708-01a08ffd75c0")]
    [BurcatUnique(nameof(Name))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.SelectOnly)]
    [Description("A country and its standard identifying codes.")]
    public class Country : BurcatObject, IInterfaceObject
    {
        [Length(1, 64)]
        public string Name { get; }
        [Length(2, 2)]
        public string ISO2 { get; set; }
        [Length(3, 3)]
        public string ISO3 { get; set; }

        public Country(string name) { Name = name; }

        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is BurcatIdentifier<Member> memberID && DevOps.GetGrade(memberID) is DevOpsGrade type && (type & DevOpsGrade.System) == DevOpsGrade.System;
        public override object?[] GetBurcatConstructionValues() => [Name];
    }
}

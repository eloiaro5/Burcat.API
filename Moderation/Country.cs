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

namespace Burcat.API.Moderation
{
    [BurcatIdentity("860d6c84-e3ba-412e-a708-01a08ffd75c0")]
    [BurcatUnique(nameof(Name))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
    [Description("A country and its standard identifying codes.")]
    [DisplayName("Country")]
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
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member) => false;

        public override object?[] GetBurcatConstructionValues() => [Name];
    }
}

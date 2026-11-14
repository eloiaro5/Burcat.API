using Burcat.API.Market;
using Burcat.API.Market.Collectionables;
using Burcat.API.Market.Trading;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text;
using static Burcat.API.ICollaboration;

using System.ComponentModel;

namespace Burcat.API.Development
{
    [BurcatIdentity("f05a5af4-0b66-4450-b712-3c44442c88c1")]
    [BurcatUnique(nameof(Owner), nameof(Name))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("An application connected to Burcat, with its name, icon, and description.")]
    public abstract class Application : BurcatObject, ICollaborative, Burcat.API.System.IReport.IReportable
    {
        public static BurcatHeader BuildHeader(Guid apiKey) => new(Header.Package, Header.Name, apiKey.ToString());
        public static BurcatHeader Header { get; } = new(InterfaceOptions.PackageID, "APIKey");

        public BurcatIdentifier<DevOps> Owner { get; }
        [Length(4, 64)]
        public string Name { get; set; }
        public BurcatIdentifier<Image>? Icon { get; set; }
        [Length(32, 8192)]
        public string Description { get; set; }

        public Application(BurcatIdentifier<DevOps> owner, string name, BurcatIdentifier<Image>? icon, string description) { Owner = owner; Name = name; Icon = icon; Description = description; }

        public abstract bool VerifyKey(Guid apiKey);
        public abstract void RegenerateKey(Guid apiKey);

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => InterfaceOptions.Find(Owner).Member == member;

        public override object?[] GetBurcatConstructionValues() => [Owner, Name, Icon, Description];
    }
}

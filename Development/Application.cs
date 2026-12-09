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
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("An application connected to Burcat, with its name, icon, and description.")]
    [DisplayName("Application")]
    public abstract class Application : BurcatObject, ICollaborative, Burcat.API.Moderation.IReport.IReportable
    {
        public static BurcatHeader BuildHeader(Guid apiKey) => new(Header.Package, Header.Name, apiKey.ToString());
        public static BurcatHeader Header { get; } = new(InterfaceOptions.PackageID, "APIKey");

        public BurcatIdentifier<DevOps> Owner { get; }
        [Length(4, 64)]
        public string Name { get; set; }
        public BurcatIdentifier<Image>? Icon { get; set; }
        [Length(32, 8192)]
        public string Description { get; set; }
        /// <summary>The HTTPS URL of the page embedded for this application, or null if none is configured.</summary>
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateEmbeddedPageUrl))]
        public string? EmbeddedPageUrl { get; set; }

        public Application(BurcatIdentifier<DevOps> owner, string name, BurcatIdentifier<Image>? icon, string description) { Owner = owner; Name = name; Icon = icon; Description = description; }

        public abstract bool VerifyKey(Guid apiKey);
        public abstract void RegenerateKey(Guid apiKey);

        [NotBurcatInvokable]
        public bool SetUp(OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~OpeartionLevel.All) == 0
                && (operation == OpeartionLevel.SelectOnly || (member is not null && InterfaceLookup.Find(Owner).Member == member));


        public override object?[] GetBurcatConstructionValues() => [Owner, Name, Icon, Description];
    }
}

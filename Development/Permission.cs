using Burcat.API.Market.Collectionables;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

namespace Burcat.API.Development
{
    [Flags]
    public enum OpeartionLevel
    {
        All = 7,
        SelectOnly = 0,
        Create = 1,
        Modify = 2,
        Delete = 4
    }

    [BurcatIdentity("b454af1b-4433-4521-ae4a-8510d4e27435")]
    [Description("The access an application requests to view or change your information.")]
    public class Permission : BurcatObject, IInterfaceObject
    {
        public BurcatIdentifier<Application> Application { get; }
        public Guid InterfaceClassID { get; }
        public OpeartionLevel PermissionLevel { get; }
        public bool IsOptional { get; }

        public Permission(BurcatIdentifier<Application> application, Guid interfaceClassID, OpeartionLevel permissionLevel, bool isOptional = true) { Application = application; InterfaceClassID = interfaceClassID; PermissionLevel = permissionLevel; IsOptional = isOptional; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is BurcatIdentifier<Member> memberID && (from a in InterfaceOptions.Provider.Get<Application>() join d in InterfaceOptions.Provider.Get<DevOps>() on (Guid)a.Owner equals d.Identifier where a.Identifier == (Guid)Application && d.Member == memberID select true).Any();

        public override object?[] GetBurcatConstructionValues() => [Application, InterfaceClassID, PermissionLevel, IsOptional];
    }
}

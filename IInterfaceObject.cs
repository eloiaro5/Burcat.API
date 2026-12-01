using Burcat.API.Development;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Burcat.API
{
    public interface IInterfaceObject : IBurcatObject
    {

        [NotBurcatInvokable]
        static bool SetUp(IInterfaceObject obj, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member)
            => SetUp(obj, operation, application, member, InterfaceOptions.RootApplication.Value);

        [NotBurcatInvokable]
        static bool SetUp(IInterfaceObject obj, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member, bool trusted)
        {
            if ((operation & ~OpeartionLevel.All) != 0) return false;
            BurcatPermissionAttribute? attribute = obj.GetType().GetCustomAttribute<BurcatPermissionAttribute>(inherit: true);
            bool canApplication = (operation & ~OpeartionLevel.All) == 0 && attribute is not null && (attribute.Permissions & ~OpeartionLevel.All) == 0 && (attribute.Permissions & operation) == operation;

            if (trusted) return obj.SetUp(operation, member);
            else if (application is null || !canApplication) return false;
            else if (obj.SetUp(operation, null)) return true;
            else if (member is not BurcatIdentifier<Member> memberID || !obj.SetUp(operation, memberID)) return false;
            else return PermissionGrant.HasGrant(new(application.Identifier), memberID, obj, operation);
        }

        [NotBurcatInvokable]
        bool SetUp(OpeartionLevel operation, BurcatIdentifier<Member>? member) => false;
    }
}

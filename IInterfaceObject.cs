using Burcat.API.Development;
using BurcatProtocol;
using BurcatProtocol.Annotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Burcat.API
{
    public interface IInterfaceObject : IBurcatObject
    {
        [NotBurcatInvokable]
        static bool SetUp(IInterfaceObject obj, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member, bool trusted)
            => Authorization.IsAllowed(obj, operation, application, member, trusted);

        [NotBurcatInvokable]
        bool SetUp(OpeartionLevel operation, BurcatIdentifier<Member>? member) => false;
    }
}

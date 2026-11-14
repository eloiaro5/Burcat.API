using BurcatProtocol;
using BurcatProtocol.Annotations;
using Burcat.API.Development;
using System;
using System.Collections.Generic;
using System.Text;

namespace Burcat.API
{
    public interface IInterfaceObject : IBurcatObject
    {
        /// <summary>Checks domain creation rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldCreate(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, PermissionLevel.Create, obj.ShouldCreate);

        /// <summary>Checks domain selection rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldSelect(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, PermissionLevel.SelectOnly, obj.ShouldSelect);

        /// <summary>Checks domain modification rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldModify(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, PermissionLevel.Modify, obj.ShouldModify);

        /// <summary>Checks domain deletion rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldDelete(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, PermissionLevel.Delete, obj.ShouldDelete);

        [NotBurcatInvokable]
        bool ShouldCreate(BurcatIdentifier<Member>? member) => false;
        [NotBurcatInvokable]
        bool ShouldSelect(BurcatIdentifier<Member>? member) => false;
        [NotBurcatInvokable]
        bool ShouldModify(BurcatIdentifier<Member>? member);
        /// <summary>Determines whether a member may delete this object. Deletion is denied unless explicitly permitted.</summary>
        [NotBurcatInvokable]
        bool ShouldDelete(BurcatIdentifier<Member>? member) => false;
    }
}

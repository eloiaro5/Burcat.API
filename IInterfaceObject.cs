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
        /// <summary>Checks domain creation rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldCreate(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, OpeartionLevel.Create, obj.ShouldCreate);

        /// <summary>Checks domain selection rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldSelect(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, OpeartionLevel.SelectOnly, obj.ShouldSelect);

        /// <summary>Checks domain modification rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldModify(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, OpeartionLevel.Modify, obj.ShouldModify);

        /// <summary>Checks domain deletion rights and, for an application request, the member's grant.</summary>
        [NotBurcatInvokable]
        public static bool ShouldDelete(IInterfaceObject obj, Application? application, BurcatIdentifier<Member>? member, bool trusted = false)
            => InterfaceOptions.Authorize(obj, application, trusted, member, OpeartionLevel.Delete, obj.ShouldDelete);

        [NotBurcatInvokable]
        bool ShouldCreate(BurcatIdentifier<Member>? member) => false;
        [NotBurcatInvokable]
        bool ShouldSelect(BurcatIdentifier<Member>? member) => false;
        [NotBurcatInvokable]
        bool ShouldModify(BurcatIdentifier<Member>? member);
        /// <summary>Determines whether a member may delete this object. Deletion is denied unless explicitly permitted.</summary>
        [NotBurcatInvokable]
        bool ShouldDelete(BurcatIdentifier<Member>? member) => false;
        [NotBurcatInvokable]
        void Personalize(BurcatIdentifier<Member>? member) { }

        [NotBurcatInvokable]
        static bool SetUp(IInterfaceObject obj, OpeartionLevel operation, Application? application, BurcatIdentifier<Member>? member)
        {
            BurcatPermissionAttribute? attribute = obj.GetType().GetCustomAttribute<BurcatPermissionAttribute>(inherit: true);
            bool canApplication = (operation & ~OpeartionLevel.All) == 0 && attribute is not null && (attribute.Permissions & ~OpeartionLevel.All) == 0 && (attribute.Permissions & operation) == operation;

            if (InterfaceOptions.RootApplication.Value) return obj.SetUp(operation, member);
            else if (application is null || !canApplication) return false;
            else if (member is not BurcatIdentifier<Member> memberID) return obj.SetUp(operation, null);
            else return PermissionGrant.HasGrant(new(application.Identifier), memberID, obj, operation) && obj.SetUp(operation, memberID);
        }

        [NotBurcatInvokable]
        bool SetUp(OpeartionLevel operation, BurcatIdentifier<Member>? member) => true;
    }
}

using Burcat.API.Development;
using Burcat.API.Market;
using Burcat.API.Market.Passes;
using Burcat.API.Media;
using Burcat.API.System;
using BurcatProtocol;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Burcat.API
{
    public static partial class DataValidator
    {
        public static ValidationResult? ValidatePermissionGrantPermission(PermissionGrant grant)
        {
            Permission? permission = InterfaceOptions.TryFind(grant.Permission);
            if (permission is null || !BurcatChat.AcceptedIdentities.TryGetType(permission.InterfaceClassID, out Type? targetType)
                || !typeof(IInterfaceObject).IsAssignableFrom(targetType)
                || !InterfaceOptions.IsApplicationPermissionAllowed(targetType, permission.PermissionLevel))
                return new ValidationResult("The requested permission exceeds the target class's allowed application permissions.");
            return ValidationResult.Success;
        }

        public static ValidationResult? ValidateApplicationCollaboration(ApplicationCollaboration collaboration)
        {
            //if (collaboration.With.Equals(collaboration.Application.Creator)) return new("Cannot create an application collaboration with the application owner.");
            //else return ValidationResult.Success;
            return ValidationResult.Success;
        }
    }
}

using Burcat.API.Development;
using Burcat.API.Market;
using Burcat.API.Market.Passes;
using Burcat.API.Media;
using Burcat.API.Moderation;
using BurcatProtocol;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Burcat.API
{
    public static partial class DataValidator
    {
        /// <summary>Validates an optional absolute HTTPS URL for an embedded application page.</summary>
        public static ValidationResult? ValidateEmbeddedPageUrl(string? url)
        {
            if (url is null || (url == url.Trim() && Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) && uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo)))
                return ValidationResult.Success;
            return new ValidationResult("The embedded page URL must be an absolute HTTPS URL without credentials.");
        }

        public static ValidationResult? ValidatePermissionGrantPermission(PermissionGrant grant)
        {
            Permission? permission = InterfaceLookup.TryFind(grant.Permission);
            if (permission is null || !BurcatChat.AcceptedIdentities.TryGetType(permission.InterfaceClassID, out Type? targetType)
                || !typeof(IInterfaceObject).IsAssignableFrom(targetType)
                || !ApplicationAuthorization.IsAllowed(targetType, permission.PermissionLevel))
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

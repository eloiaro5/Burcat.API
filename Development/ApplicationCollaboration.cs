using BurcatProtocol;
using BurcatProtocol.Annotations;
using static Burcat.API.ICollaboration;

using System.ComponentModel;

namespace Burcat.API.Development
{
    [BurcatIdentity("c89b0379-b24a-4a56-aa92-257b39eb934f")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateApplicationCollaboration))]
    [BurcatUnique(nameof(Application), nameof(With))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("A developer's collaboration on an application.")]
    public class ApplicationCollaboration : BurcatObject, ICollaboration
    {
        public BurcatIdentifier<Application> Application { get; }
        public BurcatIdentifier<DevOps> With { get; }

        BurcatIdentifier<Member> ICollaboration.With => (from d in InterfaceOptions.Provider.Get<DevOps>() where d == With select d.Member).First();
        BurcatIdentifier<ICollaborative> ICollaboration.About => Application.Downcast<ICollaborative>();

        public ApplicationCollaboration(BurcatIdentifier<Application> application, BurcatIdentifier<DevOps> with) { Application = application; With = with; }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => member is not null && (from a in InterfaceOptions.Provider.Get<Application>() join d in InterfaceOptions.Provider.Get<DevOps>() on (Guid)a.Owner equals d.Identifier where a == Application && d.Member == member select true).Any();

        public override object?[] GetBurcatConstructionValues() => [Application, With];
    }
}

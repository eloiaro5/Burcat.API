using BurcatProtocol;
using BurcatProtocol.Annotations;
using static Burcat.API.ICollaboration;

using System.ComponentModel;

namespace Burcat.API.Development
{
    [BurcatIdentity("c89b0379-b24a-4a56-aa92-257b39eb934f")]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateApplicationCollaboration))]
    [BurcatUnique(nameof(Application), nameof(With))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A developer's collaboration on an application.")]
    [DisplayName("Application collaboration")]
    public class ApplicationCollaboration : BurcatObject, ICollaboration
    {
        public BurcatIdentifier<Application> Application { get; }
        public BurcatIdentifier<DevOps> With { get; }

        BurcatIdentifier<Member> ICollaboration.With => (from d in InterfaceOptions.Provider.Get<DevOps>() where d == With select d.Member).First();
        BurcatIdentifier<ICollaborative> ICollaboration.About => Application.Downcast<ICollaborative>();

        public ApplicationCollaboration(BurcatIdentifier<Application> application, BurcatIdentifier<DevOps> with) { Application = application; With = with; }

        [NotBurcatInvokable]
        public bool SetUp(OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~OpeartionLevel.All) == 0 && (operation == OpeartionLevel.SelectOnly
                || (member is not null && (from a in InterfaceOptions.Provider.Get<Application>() join d in InterfaceOptions.Provider.Get<DevOps>() on (Guid)a.Owner equals d.Identifier where a == Application && d.Member == member select true).Any()));


        public override object?[] GetBurcatConstructionValues() => [Application, With];
    }
}

using BurcatProtocol;
using BurcatProtocol.Annotations;
using System.ComponentModel.DataAnnotations;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("a744e0b1-fe53-4e46-9f6e-18b9b109a9a1")]
    [BurcatUnique(nameof(Owner), nameof(Name))]
    [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateIconography))]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("A profile picture a member can use, with a name and content rating.")]
    [DisplayName("Profile picture")]
    public class MemberIconography : BurcatObject, IInterfaceObject, IIconography
    {
        public BurcatIdentifier<Member> Owner { get; }
        public BurcatIdentifier<Image> Icon { get; }
        [Length(1, 32)]
        public string Name { get; set; }

        BurcatIdentifier<IProfile> IIconography.Owner => Owner.Downcast<IProfile>();

        public MemberIconography(BurcatIdentifier<Member> owner, BurcatIdentifier<Image> icon, [Length(1, 32)] string name) { Owner = owner; Icon = icon; Name = name; }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0 && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || (member is not null && Owner == member));


        public override object?[] GetBurcatConstructionValues() => [Owner, Icon, Name];
    }
}

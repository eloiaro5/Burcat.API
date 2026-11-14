using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("5c0ea179-74df-4391-bb47-473fc9229bca")]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("An image used in posts, comments, profile pictures, or other content.")]
    public class Image : BurcatObject, IInterfaceObject
    {
        [NotBurcatInvokable]
        public static string ImagesPath { get; set; } = "C:/Media/Images/";

        public static byte[] ResizeImage(byte[] data, int width, int height)
        {
            using var image = SixLabors.ImageSharp.Image.Load([.. data]);
            image.Mutate(x => x.Resize(width, height));

            using var ms = new MemoryStream();
            image.SaveAsPng(ms);

            return ms.ToArray();
        }

        public BurcatIdentifier<Member> Creator { get; }
        public BurcatIdentifier<Politeness> Politeness { get; set; }

        public Image(BurcatIdentifier<Member> creator, BurcatIdentifier<Politeness> politeness) { Creator = creator; Politeness = politeness; }

        [ParameterlessRollbackAction(nameof(DeleteImage))]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Modify)]
        public virtual void SetImage([BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateImageData))] byte[] data) => File.WriteAllBytes($"{ImagesPath}{Identifier}.png", ResizeImage(data, 512, 512));
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Delete)]
        [Burcat.API.Media.BurcatMediaDeletion]
        public virtual void DeleteImage()
        {
            if (File.Exists($"{ImagesPath}{Identifier}.png"))
                File.Delete($"{ImagesPath}{Identifier}.png");
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.SelectOnly)]
        public virtual byte[] GetImage()
        {
            if (File.Exists($"{ImagesPath}{Identifier}.png")) return [.. File.ReadAllBytes($"{ImagesPath}{Identifier}.png")];
            else throw new FileNotFoundException("The image does not exist");
        }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => Creator == member;

        public override object?[] GetBurcatConstructionValues() => [Creator, Politeness];
    }
}

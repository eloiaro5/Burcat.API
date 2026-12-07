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
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Create | Burcat.API.Development.OpeartionLevel.Modify | Burcat.API.Development.OpeartionLevel.Delete)]
    [Description("An image used in posts, comments, profile pictures, or other content.")]
    [DisplayName("Image")]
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
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Modify)]
        public virtual void SetImage([BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateImageData))] byte[] data) => File.WriteAllBytes($"{ImagesPath}{Identifier}.png", ResizeImage(data, 512, 512));
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.Modify)]
        [BurcatCustomValidation(typeof(DataValidator), nameof(DataValidator.ValidateMediaFileDeletion))]
        public virtual void DeleteImage()
        {
            if (File.Exists($"{ImagesPath}{Identifier}.png"))
                File.Delete($"{ImagesPath}{Identifier}.png");
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.OpeartionLevel.SelectOnly)]
        public virtual byte[] GetImage()
        {
            if (File.Exists($"{ImagesPath}{Identifier}.png")) return [.. File.ReadAllBytes($"{ImagesPath}{Identifier}.png")];
            else throw new FileNotFoundException("The image does not exist");
        }

        [NotBurcatInvokable]
        public bool SetUp(Burcat.API.Development.OpeartionLevel operation, BurcatIdentifier<Member>? member)
            => (operation & ~Burcat.API.Development.OpeartionLevel.All) == 0 && (operation == Burcat.API.Development.OpeartionLevel.SelectOnly || Creator == member);


        public override object?[] GetBurcatConstructionValues() => [Creator, Politeness];
    }
}

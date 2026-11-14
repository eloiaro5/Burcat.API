using BurcatProtocol;
using BurcatProtocol.Annotations;
using BurcatProtocol.Transactions;
using FFMpegCore;
using FFMpegCore.Pipes;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

using System.ComponentModel;

namespace Burcat.API
{
    [BurcatIdentity("ef10c94a-3577-407c-976a-17b49d107fb8")]
    [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Create | Burcat.API.Development.PermissionLevel.Modify | Burcat.API.Development.PermissionLevel.Delete)]
    [Description("A video shared as part of content on Burcat.")]
    public class Video : BurcatObject, IInterfaceObject
    {
        [NotBurcatInvokable]
        public static string VideosPath { get; set; } = "C:/Media/Videos/";

        public static bool ValidateVideo(byte[] data)
        {
            bool isMP4 = data[4] == 'f' && data[5] == 't' && data[6] == 'y' && data[7] == 'p';

            return isMP4;
        }

        public BurcatIdentifier<Member> Creator { get; }
        public BurcatIdentifier<Politeness> Politeness { get; set; }

        public Video(BurcatIdentifier<Member> creator, BurcatIdentifier<Politeness> politeness) { Creator = creator; Politeness = politeness; }

        [ParameterlessRollbackAction(nameof(DeleteVideo))]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Modify)]
        public void SetVideo(byte[] data)
        {
            if (ValidateVideo(data)) File.WriteAllBytes($"{VideosPath}{Identifier}.mp4", data);
            else throw new ArgumentException("The data is not from a MP4 video", nameof(data));
        }

        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.Delete)]
        [Burcat.API.Media.BurcatMediaDeletion]
        public virtual void DeleteVideo()
        {
            if (File.Exists($"{VideosPath}{Identifier}.mp4"))
                File.Delete($"{VideosPath}{Identifier}.mp4");
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.SelectOnly)]
        public virtual int GetVideoLength()
        {
            if (File.Exists($"{VideosPath}{Identifier}.mp4")) return FFProbe.Analyse($"{VideosPath}{Identifier}.mp4").Duration.Seconds;
            else throw new FileNotFoundException("The video does not exist");
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.SelectOnly)]
        public virtual byte[] GetVideo(int fromSecond, int toSecond)
        {
            if (!File.Exists($"{VideosPath}{Identifier}.mp4")) throw new FileNotFoundException("The video does not exist");
            else if (toSecond <= fromSecond) throw new ArgumentException("End must be greater than start");
            else
            {
                MemoryStream outputStream = new();
                StreamPipeSource inputPipe = new(new MemoryStream(File.ReadAllBytes($"{VideosPath}{Identifier}.mp4")));
                StreamPipeSink outputPipe = new(outputStream);

                FFMpegArguments
                    .FromPipeInput(inputPipe, options => options.Seek(TimeSpan.FromSeconds(fromSecond)))
                    .OutputToPipe(outputPipe, options => options
                        .WithDuration(TimeSpan.FromSeconds(toSecond - fromSecond))
                        .WithVideoCodec("copy") // <-- no re-encoding
                        .WithAudioCodec("copy")) // <-- no re-encoding
                    .ProcessSynchronously();

                return outputStream.ToArray();
            }
        }

        [AtomicAction]
        [Burcat.API.Development.BurcatPermission(Burcat.API.Development.PermissionLevel.SelectOnly)]
        public virtual byte[] GetVideo()
        {
            if (File.Exists($"{VideosPath}{Identifier}.png")) return File.ReadAllBytes($"{VideosPath}{Identifier}.mp4");
            else throw new FileNotFoundException("The video does not exist");
        }

        public bool ShouldCreate(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldSelect(BurcatIdentifier<Member>? member) => true;
        [NotBurcatInvokable]
        public bool ShouldDelete(BurcatIdentifier<Member>? member) => ShouldModify(member);
        public bool ShouldModify(BurcatIdentifier<Member>? member) => Creator == member;

        public override object?[] GetBurcatConstructionValues() => [Creator, Politeness];
    }
}

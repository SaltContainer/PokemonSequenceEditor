using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterAnimeScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAnimeScale;
        public override string Name => "ClusterAnimeScale";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("frame1")]
		public int Frame1 { get; set; }
		[CommandValueName("scale1")]
		public Vector3 Scale1 { get; set; }
		[CommandValueName("frame2")]
		public int Frame2 { get; set; }
		[CommandValueName("scale2")]
		public Vector3 Scale2 { get; set; }
		[CommandValueName("frame3")]
		public int Frame3 { get; set; }
		[CommandValueName("scale3")]
		public Vector3 Scale3 { get; set; }
		[CommandValueName("frame4")]
		public int Frame4 { get; set; }
		[CommandValueName("scale4")]
		public Vector3 Scale4 { get; set; }
		[CommandValueName("frame5")]
		public int Frame5 { get; set; }
		[CommandValueName("scale5")]
		public Vector3 Scale5 { get; set; }

        public ClusterAnimeScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Frame1 = values.GetValueOrDefault("frame1")?.ParseInt() ?? -1;
            Scale1 = values.GetValueOrDefault("scale1")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame2 = values.GetValueOrDefault("frame2")?.ParseInt() ?? -1;
            Scale2 = values.GetValueOrDefault("scale2")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame3 = values.GetValueOrDefault("frame3")?.ParseInt() ?? -1;
            Scale3 = values.GetValueOrDefault("scale3")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame4 = values.GetValueOrDefault("frame4")?.ParseInt() ?? -1;
            Scale4 = values.GetValueOrDefault("scale4")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame5 = values.GetValueOrDefault("frame5")?.ParseInt() ?? -1;
            Scale5 = values.GetValueOrDefault("scale5")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
        }
    }
}

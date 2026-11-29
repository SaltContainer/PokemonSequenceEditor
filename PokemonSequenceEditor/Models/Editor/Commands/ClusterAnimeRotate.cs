using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterAnimeRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAnimeRotate;
        public override string Name => "ClusterAnimeRotate";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("frame1")]
		public int Frame1 { get; set; }
		[CommandValueName("rotate1")]
		public Vector3 Rotate1 { get; set; }
		[CommandValueName("frame2")]
		public int Frame2 { get; set; }
		[CommandValueName("rotate2")]
		public Vector3 Rotate2 { get; set; }
		[CommandValueName("frame3")]
		public int Frame3 { get; set; }
		[CommandValueName("rotate3")]
		public Vector3 Rotate3 { get; set; }
		[CommandValueName("frame4")]
		public int Frame4 { get; set; }
		[CommandValueName("rotate4")]
		public Vector3 Rotate4 { get; set; }
		[CommandValueName("frame5")]
		public int Frame5 { get; set; }
		[CommandValueName("rotate5")]
		public Vector3 Rotate5 { get; set; }

        public ClusterAnimeRotate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Frame1 = values.GetValueOrDefault("frame1")?.ParseInt() ?? -1;
            Rotate1 = values.GetValueOrDefault("rotate1")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame2 = values.GetValueOrDefault("frame2")?.ParseInt() ?? -1;
            Rotate2 = values.GetValueOrDefault("rotate2")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame3 = values.GetValueOrDefault("frame3")?.ParseInt() ?? -1;
            Rotate3 = values.GetValueOrDefault("rotate3")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame4 = values.GetValueOrDefault("frame4")?.ParseInt() ?? -1;
            Rotate4 = values.GetValueOrDefault("rotate4")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame5 = values.GetValueOrDefault("frame5")?.ParseInt() ?? -1;
            Rotate5 = values.GetValueOrDefault("rotate5")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}

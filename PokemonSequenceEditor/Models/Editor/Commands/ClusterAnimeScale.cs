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

        public ClusterAnimeScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Frame1 = bdspCommand.Macro.GetValue("frame1")?.ParseInt() ?? -1;
            Scale1 = bdspCommand.Macro.GetValue("scale1")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame2 = bdspCommand.Macro.GetValue("frame2")?.ParseInt() ?? -1;
            Scale2 = bdspCommand.Macro.GetValue("scale2")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame3 = bdspCommand.Macro.GetValue("frame3")?.ParseInt() ?? -1;
            Scale3 = bdspCommand.Macro.GetValue("scale3")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame4 = bdspCommand.Macro.GetValue("frame4")?.ParseInt() ?? -1;
            Scale4 = bdspCommand.Macro.GetValue("scale4")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Frame5 = bdspCommand.Macro.GetValue("frame5")?.ParseInt() ?? -1;
            Scale5 = bdspCommand.Macro.GetValue("scale5")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
        }
    }
}

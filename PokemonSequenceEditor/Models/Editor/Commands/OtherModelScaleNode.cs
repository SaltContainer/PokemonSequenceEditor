using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OtherModelScaleNode : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OtherModelScaleNode;
        public override string Name => "OtherModelScaleNode";
        public override string Color => "violet";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("reset")]
		public bool Reset { get; set; }
		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("origin")]
		public bool Origin { get; set; }

        public OtherModelScaleNode(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)values.GetValueOrDefault("node")?.ParseInt() ?? 0;
            Reset = values.GetValueOrDefault("reset")?.ParseBool() ?? false;
            Scale = values.GetValueOrDefault("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            Origin = values.GetValueOrDefault("origin")?.ParseBool() ?? false;
        }
    }
}

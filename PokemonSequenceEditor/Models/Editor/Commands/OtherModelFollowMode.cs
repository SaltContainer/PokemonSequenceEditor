using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OtherModelFollowMode : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OtherModelFollowMode;
        public override string Name => "OtherModelFollowMode";
        public override string Color => "violet";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("isPos")]
		public bool IsPos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("isScl")]
		public bool IsScl { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }

        public OtherModelFollowMode(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            IsPos = values.GetValueOrDefault("isPos")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            IsScl = values.GetValueOrDefault("isScl")?.ParseBool() ?? true;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}

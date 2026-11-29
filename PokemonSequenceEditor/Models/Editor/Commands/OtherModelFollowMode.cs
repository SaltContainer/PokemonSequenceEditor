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

        public OtherModelFollowMode(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            IsPos = bdspCommand.Macro.GetValue("isPos")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? true;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}

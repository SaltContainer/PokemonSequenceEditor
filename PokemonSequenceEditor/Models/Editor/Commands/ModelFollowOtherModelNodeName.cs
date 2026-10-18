using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelFollowOtherModelNodeName : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelFollowOtherModelNodeName;
        public override string Name => "ModelFollowOtherModelNodeName";
        public override string Color => "violet";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool IsEnable { get; set; }
		public SEQ_DEF_POS Pos { get; set; }
		public string Node { get; set; }
		public Vector3 PosOfs { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }

        public ModelFollowOtherModelNodeName(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Pos = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            PosOfs = bdspCommand.Macro.GetValue("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? false;
        }
    }
}

using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelFollowTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelFollowTrainer;
        public override string Name => "ModelFollowTrainer";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool IsEnable { get; set; }
		public SEQ_DEF_TRAINER Trg { get; set; }
		public string Node { get; set; }
		public bool IsPos { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Rot { get; set; }
		public bool ChangeLight { get; set; }
		public bool CheckVisible { get; set; }

        public ModelFollowTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            IsPos = bdspCommand.Macro.GetValue("isPos")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? true;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            ChangeLight = bdspCommand.Macro.GetValue("changeLight")?.ParseBool() ?? false;
            CheckVisible = bdspCommand.Macro.GetValue("checkVisible")?.ParseBool() ?? false;
        }
    }
}

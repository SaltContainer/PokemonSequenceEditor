using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleFollowTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleFollowTrainer;
        public override string Name => "DprParticleFollowTrainer";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool IsEnable { get; set; }
		public SEQ_DEF_TRAINER Trg { get; set; }
		public int NodeIndex { get; set; }
		public bool IsPos { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Rot { get; set; }
		public bool IsAnimScl { get; set; }
		public bool IsLocalScl { get; set; }

        public DprParticleFollowTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            NodeIndex = bdspCommand.Macro.GetValue("nodeIndex")?.ParseInt() ?? 0;
            IsPos = bdspCommand.Macro.GetValue("isPos")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? true;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsAnimScl = bdspCommand.Macro.GetValue("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = bdspCommand.Macro.GetValue("isLocalScl")?.ParseBool() ?? false;
        }
    }
}

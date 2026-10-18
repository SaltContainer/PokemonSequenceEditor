using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleMoveRelativeTrainer;
        public override string Name => "DprParticleMoveRelativeTrainer";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER Trg { get; set; }
		public int NodeIndex { get; set; }
		public Vector3 Pos { get; set; }
		public bool IsRot { get; set; }
		public bool ForceUpdate { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprParticleMoveRelativeTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            NodeIndex = bdspCommand.Macro.GetValue("nodeIndex")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}

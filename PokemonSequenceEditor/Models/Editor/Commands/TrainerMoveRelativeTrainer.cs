using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerMoveRelativeTrainer;
        public override string Name => "TrainerMoveRelativeTrainer";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_TRAINER MoveTrg { get; set; }
		[CommandValueName("moveNode")]
		public string MoveNode { get; set; }
		[CommandValueName("posTrg")]
		public SEQ_DEF_TRAINER PosTrg { get; set; }
		[CommandValueName("posNode")]
		public string PosNode { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public TrainerMoveRelativeTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MoveTrg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("moveTrg")?.ParseInt() ?? 0;
            MoveNode = bdspCommand.Macro.GetValue("moveNode")?.ParseString() ?? string.Empty;
            PosTrg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? 0;
            PosNode = bdspCommand.Macro.GetValue("posNode")?.ParseString() ?? string.Empty;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}

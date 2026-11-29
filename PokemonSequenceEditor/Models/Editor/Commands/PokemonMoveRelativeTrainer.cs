using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMoveRelativeTrainer;
        public override string Name => "PokemonMoveRelativeTrainer";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_POS MoveTrg { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PokemonMoveRelativeTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MoveTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("moveTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}

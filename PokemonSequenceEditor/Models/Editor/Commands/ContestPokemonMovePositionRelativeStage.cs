using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonMovePositionRelativeStage : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonMovePositionRelativeStage;
        public override string Name => "ContestPokemonMovePositionRelativeStage";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public bool IsRotPos { get; set; }
		public bool IsFlip { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElem { get; set; }

        public ContestPokemonMovePositionRelativeStage(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? false;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}

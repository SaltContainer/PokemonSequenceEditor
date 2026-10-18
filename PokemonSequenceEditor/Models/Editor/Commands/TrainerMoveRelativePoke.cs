using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerMoveRelativePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerMoveRelativePoke;
        public override string Name => "TrainerMoveRelativePoke";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER_ADD MoveTrg { get; set; }
		public SEQ_DEF_POS PosTrg { get; set; }
		public SEQ_DEF_NODE Node { get; set; }
		public Vector3 Pos { get; set; }
		public int Rate { get; set; }
		public bool IsFlip { get; set; }
		public bool IsScale { get; set; }
		public bool IsRot { get; set; }
		public bool IsRotPos { get; set; }
		public bool ForceUpdate { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElem { get; set; }

        public TrainerMoveRelativePoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MoveTrg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("moveTrg")?.ParseInt() ?? 0;
            PosTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rate = bdspCommand.Macro.GetValue("rate")?.ParseInt() ?? 100;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsScale = bdspCommand.Macro.GetValue("isScale")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? true;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}

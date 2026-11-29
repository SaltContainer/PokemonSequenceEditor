using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonMoveRelativePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonMoveRelativePoke;
        public override string Name => "ContestPokemonMoveRelativePoke";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_POS MoveTrg { get; set; }
		[CommandValueName("posTrg")]
		public SEQ_DEF_POS PosTrg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }
		[CommandValueName("rate")]
		public int Rate { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("isRotPos")]
		public bool IsRotPos { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public ContestPokemonMoveRelativePoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MoveTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("moveTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            PosTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("posTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rate = bdspCommand.Macro.GetValue("rate")?.ParseInt() ?? 100;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? true;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}

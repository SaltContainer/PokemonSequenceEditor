using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonUndiscoveredSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonUndiscoveredSet;
        public override string Name => "DprPokemonUndiscoveredSet";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("startColor")]
		public Vector3 StartColor { get; set; }
		[CommandValueName("endColor")]
		public Vector3 EndColor { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("isForce")]
		public bool IsForce { get; set; }

        public DprPokemonUndiscoveredSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            StartColor = bdspCommand.Macro.GetValue("startColor")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            StartColor = bdspCommand.Macro.GetValue("endColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            IsForce = bdspCommand.Macro.GetValue("isForce")?.ParseBool() ?? false;
        }
    }
}

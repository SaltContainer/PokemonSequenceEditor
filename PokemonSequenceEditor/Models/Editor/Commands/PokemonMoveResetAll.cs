using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMoveResetAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMoveResetAll;
        public override string Name => "PokemonMoveResetAll";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PokemonMoveResetAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}

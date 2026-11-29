using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonMoveResetAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonMoveResetAll;
        public override string Name => "DprPokemonMoveResetAll";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public DprPokemonMoveResetAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)bdspCommand.Macro.GetValue("place")?.ParseInt() ?? 0;
        }
    }
}

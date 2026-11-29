using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonMoveReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonMoveReset;
        public override string Name => "DprPokemonMoveReset";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public DprPokemonMoveReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)bdspCommand.Macro.GetValue("place")?.ParseInt() ?? 0;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonActive : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonActive;
        public override string Name => "ContestPokemonActive";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("active")]
		public bool Active { get; set; }

        public ContestPokemonActive(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Active = bdspCommand.Macro.GetValue("active")?.ParseBool() ?? true;
        }
    }
}

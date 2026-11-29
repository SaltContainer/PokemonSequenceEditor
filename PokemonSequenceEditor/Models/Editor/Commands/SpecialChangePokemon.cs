using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChangePokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChangePokemon;
        public override string Name => "SpecialChangePokemon";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("noLoad")]
		public bool NoLoad { get; set; }

        public SpecialChangePokemon(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            NoLoad = bdspCommand.Macro.GetValue("noLoad")?.ParseBool() ?? false;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChangeReferencePokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChangeReferencePokemon;
        public override string Name => "SpecialChangeReferencePokemon";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		public SEQ_DEF_POS Ref;
		[CommandValueName("noLoad")]
		public bool NoLoad { get; set; }

        public SpecialChangeReferencePokemon(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Ref = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("ref")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            NoLoad = bdspCommand.Macro.GetValue("noLoad")?.ParseBool() ?? false;
        }
    }
}

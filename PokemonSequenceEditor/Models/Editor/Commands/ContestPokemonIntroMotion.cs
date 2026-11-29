using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonIntroMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonIntroMotion;
        public override string Name => "ContestPokemonIntroMotion";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("height")]
		public float Height { get; set; }
		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public ContestPokemonIntroMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Height = bdspCommand.Macro.GetValue("height")?.ParseFloat() ?? 100.0f;
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)bdspCommand.Macro.GetValue("place")?.ParseInt() ?? 0;
        }
    }
}

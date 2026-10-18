using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonIntroMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonIntroMotion;
        public override string Name => "PokemonIntroMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadPokemonIntro";

		public SEQ_DEF_POS Trg { get; set; }
		public float Height { get; set; }
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public PokemonIntroMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Height = bdspCommand.Macro.GetValue("height")?.ParseFloat() ?? 100.0f;
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)bdspCommand.Macro.GetValue("place")?.ParseInt() ?? 0;
        }
    }
}

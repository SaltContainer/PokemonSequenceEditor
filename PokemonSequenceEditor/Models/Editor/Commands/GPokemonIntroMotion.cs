using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonIntroMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonIntroMotion;
        public override string Name => "GPokemonIntroMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadGPokemonIntro";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("landSpeed")]
		public int LandSpeed { get; set; }
		[CommandValueName("roraEffCnt")]
		public int RoraEffCnt { get; set; }

        public GPokemonIntroMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            LandSpeed = bdspCommand.Macro.GetValue("landSpeed")?.ParseInt() ?? 5;
            RoraEffCnt = bdspCommand.Macro.GetValue("roraEffCnt")?.ParseInt() ?? 36;
        }
    }
}

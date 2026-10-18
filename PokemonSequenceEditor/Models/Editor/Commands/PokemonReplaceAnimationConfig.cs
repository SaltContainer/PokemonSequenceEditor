using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonReplaceAnimationConfig : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonReplaceAnimationConfig;
        public override string Name => "PokemonReplaceAnimationConfig";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadPokemonAnimationConfigReplace";

		public SEQ_DEF_POS Trg { get; set; }
		public string Cfgfile { get; set; }
		public string Pakfile { get; set; }

        public PokemonReplaceAnimationConfig(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Cfgfile = bdspCommand.Macro.GetValue("cfgfile")?.ParseString() ?? string.Empty;
            Pakfile = bdspCommand.Macro.GetValue("pakfile")?.ParseString() ?? string.Empty;
        }
    }
}

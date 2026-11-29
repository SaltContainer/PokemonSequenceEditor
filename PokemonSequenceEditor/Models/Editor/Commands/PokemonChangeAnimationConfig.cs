using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonChangeAnimationConfig : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonChangeAnimationConfig;
        public override string Name => "PokemonChangeAnimationConfig";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("animConfType")]
		public SEQ_DEF_ANIMCONF AnimConfType { get; set; }

        public PokemonChangeAnimationConfig(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            AnimConfType = (SEQ_DEF_ANIMCONF?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}

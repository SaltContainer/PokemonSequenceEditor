using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialPokemonRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialPokemonRenderVisible;
        public override string Name => "SpecialPokemonRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("trgPoke")]
		public SEQ_DEF_POS TrgPoke { get; set; }
		[CommandValueName("model")]
		public bool Model { get; set; }
		[CommandValueName("shadow")]
		public bool Shadow { get; set; }

        public SpecialPokemonRenderVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)bdspCommand.Macro.GetValue("trgRender")?.ParseInt() ?? 0;
            TrgPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trgPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Model = bdspCommand.Macro.GetValue("model")?.ParseBool() ?? false;
            Shadow = bdspCommand.Macro.GetValue("shadow")?.ParseBool() ?? false;
        }
    }
}

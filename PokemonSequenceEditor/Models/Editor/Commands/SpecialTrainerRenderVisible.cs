using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialTrainerRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialTrainerRenderVisible;
        public override string Name => "SpecialTrainerRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("trgTra")]
		public SEQ_DEF_TRAINER_ADD TrgTra { get; set; }
		[CommandValueName("model")]
		public bool Model { get; set; }
		[CommandValueName("shadow")]
		public bool Shadow { get; set; }

        public SpecialTrainerRenderVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)bdspCommand.Macro.GetValue("trgRender")?.ParseInt() ?? 0;
            TrgTra = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trgTra")?.ParseInt() ?? 0;
            Model = bdspCommand.Macro.GetValue("model")?.ParseBool() ?? false;
            Shadow = bdspCommand.Macro.GetValue("shadow")?.ParseBool() ?? false;
        }
    }
}

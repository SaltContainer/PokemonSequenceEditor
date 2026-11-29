using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialObjectRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialObjectRenderVisible;
        public override string Name => "SpecialObjectRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("background")]
		public bool Background { get; set; }
		[CommandValueName("fieldEff")]
		public bool FieldEff { get; set; }
		[CommandValueName("groundEff")]
		public bool GroundEff { get; set; }

        public SpecialObjectRenderVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)bdspCommand.Macro.GetValue("trgRender")?.ParseInt() ?? 0;
            Background = bdspCommand.Macro.GetValue("background")?.ParseBool() ?? false;
            FieldEff = bdspCommand.Macro.GetValue("fieldEff")?.ParseBool() ?? false;
            GroundEff = bdspCommand.Macro.GetValue("groundEff")?.ParseBool() ?? false;
        }
    }
}

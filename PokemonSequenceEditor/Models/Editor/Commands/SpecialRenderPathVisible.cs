using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialRenderPathVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialRenderPathVisible;
        public override string Name => "SpecialRenderPathVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("shadowPath")]
		public bool ShadowPath { get; set; }
		[CommandValueName("yedis")]
		public bool Yedis { get; set; }
		[CommandValueName("zprePath")]
		public bool ZprePath { get; set; }

        public SpecialRenderPathVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)bdspCommand.Macro.GetValue("trgRender")?.ParseInt() ?? 0;
            ShadowPath = bdspCommand.Macro.GetValue("shadowPath")?.ParseBool() ?? false;
            Yedis = bdspCommand.Macro.GetValue("yedis")?.ParseBool() ?? false;
            ZprePath = bdspCommand.Macro.GetValue("zprePath")?.ParseBool() ?? false;
        }
    }
}

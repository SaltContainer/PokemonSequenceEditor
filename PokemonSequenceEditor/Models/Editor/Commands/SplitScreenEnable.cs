using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SplitScreenEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SplitScreenEnable;
        public override string Name => "SplitScreenEnable";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "PreloadMaskTexture";

		public bool IsEnable { get; set; }
		public SEQ_DEF_MASK_TEX_PATTERN MaskPatt { get; set; }

        public SplitScreenEnable(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? false;
            MaskPatt = (SEQ_DEF_MASK_TEX_PATTERN?)bdspCommand.Macro.GetValue("maskPatt")?.ParseInt() ?? 0;
        }
    }
}

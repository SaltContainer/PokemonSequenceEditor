using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectRadialBlurFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectRadialBlurFlg;
        public override string Name => "PostEffectRadialBlurFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }

        public PostEffectRadialBlurFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
        }
    }
}

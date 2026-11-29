using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialCheckHitCameraAABBFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialCheckHitCameraAABBFlg;
        public override string Name => "SpecialCheckHitCameraAABBFlg";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("poke")]
		public bool Poke { get; set; }
		[CommandValueName("tra")]
		public bool Tra { get; set; }

        public SpecialCheckHitCameraAABBFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Poke = bdspCommand.Macro.GetValue("poke")?.ParseBool() ?? true;
            Tra = bdspCommand.Macro.GetValue("tra")?.ParseBool() ?? true;
        }
    }
}

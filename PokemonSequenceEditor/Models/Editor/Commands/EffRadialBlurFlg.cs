using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffRadialBlurFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffRadialBlurFlg;
        public override string Name => "EffRadialBlurFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Enable { get; set; }
		public bool SubCamera { get; set; }

        public EffRadialBlurFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

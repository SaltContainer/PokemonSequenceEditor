using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLensDistortionFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLensDistortionFlg;
        public override string Name => "EffLensDistortionFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffLensDistortionFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

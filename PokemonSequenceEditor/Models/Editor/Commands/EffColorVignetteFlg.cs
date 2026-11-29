using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffColorVignetteFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffColorVignetteFlg;
        public override string Name => "EffColorVignetteFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffColorVignetteFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

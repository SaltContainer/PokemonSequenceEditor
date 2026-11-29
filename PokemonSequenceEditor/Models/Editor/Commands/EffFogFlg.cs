using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFogFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFogFlg;
        public override string Name => "EffFogFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("isReset")]
		public bool IsReset { get; set; }

        public EffFogFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RaidWallGaugeVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RaidWallGaugeVisible;
        public override string Name => "RaidWallGaugeVisible";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public RaidWallGaugeVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
        }
    }
}

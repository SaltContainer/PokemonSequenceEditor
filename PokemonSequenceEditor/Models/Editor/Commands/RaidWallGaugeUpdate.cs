using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RaidWallGaugeUpdate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RaidWallGaugeUpdate;
        public override string Name => "RaidWallGaugeUpdate";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("frame")]
		public int Frame { get; set; }

        public RaidWallGaugeUpdate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Frame = bdspCommand.Macro.GetValue("isEnable")?.ParseInt() ?? 0;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class VibrationPlay : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.VibrationPlay;
        public override string Name => "VibrationPlay";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("hash")]
		public string Hash { get; set; }

        public VibrationPlay(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Hash = bdspCommand.Macro.GetValue("hash")?.ParseString() ?? string.Empty;
        }
    }
}

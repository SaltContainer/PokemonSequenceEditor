using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class VibrationLoad : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.VibrationLoad;
        public override string Name => "VibrationLoad";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadVibration";

		[CommandValueName("hash")]
		public string Hash { get; set; }

        public VibrationLoad(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Hash = bdspCommand.Macro.GetValue("hash")?.ParseString() ?? string.Empty;
        }
    }
}

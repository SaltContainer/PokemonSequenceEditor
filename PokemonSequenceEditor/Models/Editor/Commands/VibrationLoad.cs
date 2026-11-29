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

        public VibrationLoad(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Hash = values.GetValueOrDefault("hash")?.ParseString() ?? string.Empty;
        }
    }
}

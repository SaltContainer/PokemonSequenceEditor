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

        public VibrationPlay(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Hash = values.GetValueOrDefault("hash")?.ParseString() ?? string.Empty;
        }
    }
}

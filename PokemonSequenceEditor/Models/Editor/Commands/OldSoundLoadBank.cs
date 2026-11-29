using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundLoadBank : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundLoadBank;
        public override string Name => "OldSoundLoadBank";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadSoundBank";

		[CommandValueName("event")]
		public string Event { get; set; }

        public OldSoundLoadBank(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Event = values.GetValueOrDefault("event")?.ParseString() ?? string.Empty;
        }
    }
}

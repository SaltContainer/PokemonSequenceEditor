using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundPostTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundPostTrigger;
        public override string Name => "OldSoundPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trigger")]
		public string Trigger { get; set; }

        public OldSoundPostTrigger(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trigger = values.GetValueOrDefault("trigger")?.ParseString() ?? string.Empty;
        }
    }
}

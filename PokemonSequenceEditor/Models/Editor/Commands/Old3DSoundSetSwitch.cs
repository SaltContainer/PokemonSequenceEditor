using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundSetSwitch : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundSetSwitch;
        public override string Name => "Old3DSoundSetSwitch";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("soundGroup")]
		public string SoundGroup { get; set; }
		[CommandValueName("soundName")]
		public string SoundName { get; set; }

        public Old3DSoundSetSwitch(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            SoundGroup = values.GetValueOrDefault("group")?.ParseString() ?? string.Empty;
            SoundName = values.GetValueOrDefault("name")?.ParseString() ?? string.Empty;
        }
    }
}

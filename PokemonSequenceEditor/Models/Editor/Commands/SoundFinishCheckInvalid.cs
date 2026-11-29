using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundFinishCheckInvalid : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundFinishCheckInvalid;
        public override string Name => "SoundFinishCheckInvalid";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public SoundFinishCheckInvalid(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
        }
    }
}

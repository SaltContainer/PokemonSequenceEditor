using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundPlaySe : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundPlaySe;
        public override string Name => "BelugaSoundPlaySe";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("event")]
		public string Event { get; set; }
		[CommandValueName("is3d")]
		public bool Is3d { get; set; }

        public BelugaSoundPlaySe(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Event = values.GetValueOrDefault("event")?.ParseString() ?? string.Empty;
			Is3d = values.GetValueOrDefault("is3d")?.ParseBool() ?? true;
        }
    }
}

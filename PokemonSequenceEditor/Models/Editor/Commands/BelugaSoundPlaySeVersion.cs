using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundPlaySeVersion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundPlaySeVersion;
        public override string Name => "BelugaSoundPlaySeVersion";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("pikaEvent")]
		public string PikaEvent { get; set; }
		[CommandValueName("eeveEvent")]
		public string EeveEvent { get; set; }
		[CommandValueName("is3d")]
		public bool Is3d { get; set; }

        public BelugaSoundPlaySeVersion(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            PikaEvent = values.GetValueOrDefault("pikaEvent")?.ParseString() ?? string.Empty;
            EeveEvent = values.GetValueOrDefault("eeveEvent")?.ParseString() ?? string.Empty;
            Is3d = values.GetValueOrDefault("is3d")?.ParseBool() ?? true;
        }
    }
}

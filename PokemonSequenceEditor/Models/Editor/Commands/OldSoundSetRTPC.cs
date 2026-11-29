using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundSetRTPC : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundSetRTPC;
        public override string Name => "OldSoundSetRTPC";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("rtpc")]
		public string Rtpc { get; set; }
		[CommandValueName("value")]
		public float Value { get; set; }
		[CommandValueName("intr")]
		public int Intr { get; set; }

        public OldSoundSetRTPC(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Rtpc = values.GetValueOrDefault("rtpc")?.ParseString() ?? string.Empty;
            Value = values.GetValueOrDefault("value")?.ParseFloat() ?? 0.0f;
            Intr = values.GetValueOrDefault("intr")?.ParseInt() ?? 0;
        }
    }
}

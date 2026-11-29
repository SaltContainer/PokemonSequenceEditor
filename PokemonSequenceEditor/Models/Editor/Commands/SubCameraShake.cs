using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraShake;
        public override string Name => "SubCameraShake";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("srate")]
		public float Srate { get; set; }
		[CommandValueName("erate")]
		public float Erate { get; set; }
		[CommandValueName("dec")]
		public float Dec { get; set; }
		[CommandValueName("axis")]
		public SEQ_DEF_AXIS Axis { get; set; }
		[CommandValueName("pos")]
		public bool Pos { get; set; }
		[CommandValueName("trg")]
		public bool Trg { get; set; }

        public SubCameraShake(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Srate = values.GetValueOrDefault("srate")?.ParseFloat() ?? 0.0f;
            Erate = values.GetValueOrDefault("erate")?.ParseFloat() ?? 0.0f;
            Dec = values.GetValueOrDefault("dec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)values.GetValueOrDefault("axis")?.ParseInt() ?? 0;
            Pos = values.GetValueOrDefault("pos")?.ParseBool() ?? true;
            Trg = values.GetValueOrDefault("trg")?.ParseBool() ?? true;
        }
    }
}

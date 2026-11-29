using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleSpMoveShake : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleSpMoveShake;
        public override string Name => "ParticleSpMoveShake";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("srate")]
		public float Srate { get; set; }
		[CommandValueName("erate")]
		public float Erate { get; set; }
		[CommandValueName("sdec")]
		public float Sdec { get; set; }
		[CommandValueName("edec")]
		public float Edec { get; set; }
		[CommandValueName("axis")]
		public SEQ_DEF_AXIS Axis { get; set; }

        public ParticleSpMoveShake(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Srate = values.GetValueOrDefault("srate")?.ParseFloat() ?? 0.0f;
            Erate = values.GetValueOrDefault("erate")?.ParseFloat() ?? 0.0f;
            Sdec = values.GetValueOrDefault("sdec")?.ParseFloat() ?? 0.0f;
            Edec = values.GetValueOrDefault("edec")?.ParseFloat() ?? 0.0f;
            Axis = (SEQ_DEF_AXIS?)values.GetValueOrDefault("axis")?.ParseInt() ?? 0;
        }
    }
}

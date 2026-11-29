using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffRadialBlurSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffRadialBlurSet;
        public override string Name => "EffRadialBlurSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("posx")]
		public float Posx { get; set; }
		[CommandValueName("posy")]
		public float Posy { get; set; }
		[CommandValueName("scale")]
		public float Scale { get; set; }
		[CommandValueName("intensity")]
		public float Intensity { get; set; }
		[CommandValueName("numSamples")]
		public int NumSamples { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffRadialBlurSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Posx = values.GetValueOrDefault("posx")?.ParseFloat() ?? 0.0f;
            Posy = values.GetValueOrDefault("posy")?.ParseFloat() ?? 0.0f;
            Scale = values.GetValueOrDefault("Scale")?.ParseFloat() ?? 0.0f;
            Intensity = values.GetValueOrDefault("Intensity")?.ParseFloat() ?? 0.0f;
            NumSamples = values.GetValueOrDefault("NumSamples")?.ParseInt() ?? -1;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffColorCorrectionSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffColorCorrectionSet;
        public override string Name => "EffColorCorrectionSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("colorScale")]
		public Vector3 ColorScale { get; set; }
		[CommandValueName("colorBias")]
		public Vector3 ColorBias { get; set; }
		[CommandValueName("brightness")]
		public float Brightness { get; set; }
		[CommandValueName("saturation")]
		public float Saturation { get; set; }
		[CommandValueName("contrast")]
		public float Contrast { get; set; }
		[CommandValueName("temperature")]
		public float Temperature { get; set; }
		[CommandValueName("sepiaTone")]
		public float SepiaTone { get; set; }
		[CommandValueName("inversion")]
		public bool Inversion { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }
		[CommandValueName("isReset")]
		public bool IsReset { get; set; }

        public EffColorCorrectionSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            ColorScale = values.GetValueOrDefault("colorScale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            ColorBias = values.GetValueOrDefault("colorBias")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Brightness = values.GetValueOrDefault("brightness")?.ParseFloat() ?? 1.0f;
            Saturation = values.GetValueOrDefault("saturation")?.ParseFloat() ?? 1.0f;
            Contrast = values.GetValueOrDefault("contrast")?.ParseFloat() ?? 1.0f;
            Temperature = values.GetValueOrDefault("temperature")?.ParseFloat() ?? 6500.0f;
            SepiaTone = values.GetValueOrDefault("sepiaTone")?.ParseFloat() ?? 0.0f;
            Inversion = values.GetValueOrDefault("inversion")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
        }
    }
}

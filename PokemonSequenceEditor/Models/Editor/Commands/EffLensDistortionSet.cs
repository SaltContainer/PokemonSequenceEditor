using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLensDistortionSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLensDistortionSet;
        public override string Name => "EffLensDistortionSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("mode")]
		public SEQ_DEF_MODETYPE Mode { get; set; }
		[CommandValueName("power")]
		public float Power { get; set; }
		[CommandValueName("ufov")]
		public float Ufov { get; set; }
		[CommandValueName("afov")]
		public float Afov { get; set; }
		[CommandValueName("scaleW")]
		public float ScaleW { get; set; }
		[CommandValueName("scaleH")]
		public float ScaleH { get; set; }
		[CommandValueName("offsetX")]
		public float OffsetX { get; set; }
		[CommandValueName("offsetY")]
		public float OffsetY { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffLensDistortionSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Mode = (SEQ_DEF_MODETYPE?)values.GetValueOrDefault("mode")?.ParseInt() ?? 0;
            Power = values.GetValueOrDefault("power")?.ParseFloat() ?? 1.0f;
            Ufov = values.GetValueOrDefault("Ufov")?.ParseFloat() ?? 30.0f;
            Afov = values.GetValueOrDefault("Afov")?.ParseFloat() ?? 20.0f;
            ScaleW = values.GetValueOrDefault("ScaleW")?.ParseFloat() ?? 1.0f;
            ScaleH = values.GetValueOrDefault("ScaleH")?.ParseFloat() ?? 1.0f;
            OffsetX = values.GetValueOrDefault("OffsetX")?.ParseFloat() ?? 0.0f;
            OffsetY = values.GetValueOrDefault("OffsetY")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}

using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFeedbackEffectSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFeedbackEffectSet;
        public override string Name => "EffFeedbackEffectSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("weight")]
		public float Weight { get; set; }
		[CommandValueName("rotation")]
		public float Rotation { get; set; }
		[CommandValueName("scale")]
		public float Scale { get; set; }
		[CommandValueName("hue")]
		public float Hue { get; set; }
		[CommandValueName("saturation")]
		public float Saturation { get; set; }
		[CommandValueName("brightness")]
		public float Brightness { get; set; }
		[CommandValueName("contrast")]
		public float Contrast { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffFeedbackEffectSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Weight = values.GetValueOrDefault("weight")?.ParseFloat() ?? 0.0f;
            Rotation = values.GetValueOrDefault("Rotation")?.ParseFloat() ?? 0.0f;
            Scale = values.GetValueOrDefault("Scale")?.ParseFloat() ?? 0.0f;
            Hue = values.GetValueOrDefault("Hue")?.ParseFloat() ?? 0.0f;
            Saturation = values.GetValueOrDefault("Saturation")?.ParseFloat() ?? 0.0f;
            Brightness = values.GetValueOrDefault("Brightness")?.ParseFloat() ?? 0.0f;
            Contrast = values.GetValueOrDefault("Contrast")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}

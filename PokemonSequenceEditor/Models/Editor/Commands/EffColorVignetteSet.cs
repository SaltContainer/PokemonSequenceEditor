using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffColorVignetteSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffColorVignetteSet;
        public override string Name => "EffColorVignetteSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("viType")]
		public SEQ_DEF_VIGNETTE_TYPE ViType { get; set; }
		[CommandValueName("viOffset")]
		public float ViOffset { get; set; }
		[CommandValueName("viFovDepe")]
		public float ViFovDepe { get; set; }
		[CommandValueName("viScale")]
		public float ViScale { get; set; }
		[CommandValueName("viColor")]
		public Vector3 ViColor { get; set; }
		[CommandValueName("imageCircle")]
		public float ImageCircle { get; set; }
		[CommandValueName("imageCircleFov")]
		public float ImageCircleFov { get; set; }
		[CommandValueName("widthScale")]
		public float WidthScale { get; set; }
		[CommandValueName("penumbraFov")]
		public float PenumbraFov { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffColorVignetteSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            ViType = (SEQ_DEF_VIGNETTE_TYPE?)values.GetValueOrDefault("viType")?.ParseInt() ?? 0;
            ViOffset = values.GetValueOrDefault("viOffset")?.ParseFloat() ?? 0.0f;
            ViFovDepe = values.GetValueOrDefault("viFovDepe")?.ParseFloat() ?? 0.05f;
            ViScale = values.GetValueOrDefault("viScale")?.ParseFloat() ?? 1.0f;
            ViColor = values.GetValueOrDefault("viColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            ImageCircle = values.GetValueOrDefault("imageCircle")?.ParseFloat() ?? 0.0f;
            ImageCircleFov = values.GetValueOrDefault("imageCircleFov")?.ParseFloat() ?? 0.05f;
            WidthScale = values.GetValueOrDefault("widthScale")?.ParseFloat() ?? 1.0f;
            PenumbraFov = values.GetValueOrDefault("penumbraFov")?.ParseFloat() ?? 0.05f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            SubCamera = values.GetValueOrDefault("subCamera")?.ParseBool() ?? false;
        }
    }
}

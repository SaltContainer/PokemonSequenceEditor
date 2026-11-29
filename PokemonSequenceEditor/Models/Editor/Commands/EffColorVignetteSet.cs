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

        public EffColorVignetteSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ViType = (SEQ_DEF_VIGNETTE_TYPE?)bdspCommand.Macro.GetValue("viType")?.ParseInt() ?? 0;
            ViOffset = bdspCommand.Macro.GetValue("viOffset")?.ParseFloat() ?? 0.0f;
            ViFovDepe = bdspCommand.Macro.GetValue("viFovDepe")?.ParseFloat() ?? 0.05f;
            ViScale = bdspCommand.Macro.GetValue("viScale")?.ParseFloat() ?? 1.0f;
            ViColor = bdspCommand.Macro.GetValue("viColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            ImageCircle = bdspCommand.Macro.GetValue("imageCircle")?.ParseFloat() ?? 0.0f;
            ImageCircleFov = bdspCommand.Macro.GetValue("imageCircleFov")?.ParseFloat() ?? 0.05f;
            WidthScale = bdspCommand.Macro.GetValue("widthScale")?.ParseFloat() ?? 1.0f;
            PenumbraFov = bdspCommand.Macro.GetValue("penumbraFov")?.ParseFloat() ?? 0.05f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

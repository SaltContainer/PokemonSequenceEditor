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

		public float Weight { get; set; }
		public float Rotation { get; set; }
		public float Scale { get; set; }
		public float Hue { get; set; }
		public float Saturation { get; set; }
		public float Brightness { get; set; }
		public float Contrast { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffFeedbackEffectSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Weight = bdspCommand.Macro.GetValue("weight")?.ParseFloat() ?? 0.0f;
            Rotation = bdspCommand.Macro.GetValue("Rotation")?.ParseFloat() ?? 0.0f;
            Scale = bdspCommand.Macro.GetValue("Scale")?.ParseFloat() ?? 0.0f;
            Hue = bdspCommand.Macro.GetValue("Hue")?.ParseFloat() ?? 0.0f;
            Saturation = bdspCommand.Macro.GetValue("Saturation")?.ParseFloat() ?? 0.0f;
            Brightness = bdspCommand.Macro.GetValue("Brightness")?.ParseFloat() ?? 0.0f;
            Contrast = bdspCommand.Macro.GetValue("Contrast")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

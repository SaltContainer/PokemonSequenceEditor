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

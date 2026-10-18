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

		public SEQ_DEF_MODETYPE Mode { get; set; }
		public float Power { get; set; }
		public float Ufov { get; set; }
		public float Afov { get; set; }
		public float ScaleW { get; set; }
		public float ScaleH { get; set; }
		public float OffsetX { get; set; }
		public float OffsetY { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffLensDistortionSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Mode = (SEQ_DEF_MODETYPE?)bdspCommand.Macro.GetValue("mode")?.ParseInt() ?? 0;
            Power = bdspCommand.Macro.GetValue("power")?.ParseFloat() ?? 1.0f;
            Ufov = bdspCommand.Macro.GetValue("Ufov")?.ParseFloat() ?? 30.0f;
            Afov = bdspCommand.Macro.GetValue("Afov")?.ParseFloat() ?? 20.0f;
            ScaleW = bdspCommand.Macro.GetValue("ScaleW")?.ParseFloat() ?? 1.0f;
            ScaleH = bdspCommand.Macro.GetValue("ScaleH")?.ParseFloat() ?? 1.0f;
            OffsetX = bdspCommand.Macro.GetValue("OffsetX")?.ParseFloat() ?? 0.0f;
            OffsetY = bdspCommand.Macro.GetValue("OffsetY")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

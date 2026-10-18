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

		public float Posx { get; set; }
		public float Posy { get; set; }
		public float Scale { get; set; }
		public float Intensity { get; set; }
		public int NumSamples { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffRadialBlurSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Posx = bdspCommand.Macro.GetValue("posx")?.ParseFloat() ?? 0.0f;
            Posy = bdspCommand.Macro.GetValue("posy")?.ParseFloat() ?? 0.0f;
            Scale = bdspCommand.Macro.GetValue("Scale")?.ParseFloat() ?? 0.0f;
            Intensity = bdspCommand.Macro.GetValue("Intensity")?.ParseFloat() ?? 0.0f;
            NumSamples = bdspCommand.Macro.GetValue("NumSamples")?.ParseInt() ?? -1;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

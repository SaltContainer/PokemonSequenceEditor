using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffGlareControl : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffGlareControl;
        public override string Name => "EffGlareControl";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Reset { get; set; }
		public float Luminance { get; set; }
		public float Threshold { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool SubCamera { get; set; }

        public EffGlareControl(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
            Luminance = bdspCommand.Macro.GetValue("luminance")?.ParseFloat() ?? 0.0f;
            Threshold = bdspCommand.Macro.GetValue("threshold")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

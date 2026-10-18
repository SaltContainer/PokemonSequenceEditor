using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectSpEnvironmentLightDir : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectSpEnvironmentLightDir;
        public override string Name => "DispEffectSpEnvironmentLightDir";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool IsReset { get; set; }
		public float Pitch { get; set; }
		public float Yaw { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DispEffectSpEnvironmentLightDir(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            Pitch = bdspCommand.Macro.GetValue("pitch")?.ParseFloat() ?? 0.0f;
            Yaw = bdspCommand.Macro.GetValue("yaw")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}

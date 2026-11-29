using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffDepthOfFieldSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffDepthOfFieldSet;
        public override string Name => "EffDepthOfFieldSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("autoFocus")]
		public bool AutoFocus { get; set; }
		[CommandValueName("fNum")]
		public float FNum { get; set; }
		[CommandValueName("focusDistance")]
		public float FocusDistance { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffDepthOfFieldSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            AutoFocus = bdspCommand.Macro.GetValue("autoFocus")?.ParseBool() ?? false;
            FNum = bdspCommand.Macro.GetValue("fNum")?.ParseFloat() ?? 2.0f;
            FocusDistance = bdspCommand.Macro.GetValue("focusDistance")?.ParseFloat() ?? 100.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}

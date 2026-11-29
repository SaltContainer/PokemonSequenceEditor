using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialAutoPilotTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialAutoPilotTrigger;
        public override string Name => "SpecialAutoPilotTrigger";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("button")]
		public SEQ_DEF_INPUT Button { get; set; }

        public SpecialAutoPilotTrigger(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Button = (SEQ_DEF_INPUT?)bdspCommand.Macro.GetValue("button")?.ParseInt() ?? 0;
        }
    }
}

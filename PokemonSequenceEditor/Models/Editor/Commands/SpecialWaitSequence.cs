using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialWaitSequence : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialWaitSequence;
        public override string Name => "SpecialWaitSequence";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("waitType")]
		public SEQ_DEF_WAIT WaitType { get; set; }

        public SpecialWaitSequence(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            WaitType = (SEQ_DEF_WAIT?)bdspCommand.Macro.GetValue("waitType")?.ParseInt() ?? 0;
        }
    }
}

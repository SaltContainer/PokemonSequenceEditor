using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestModelChangeAnimationState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestModelChangeAnimationState;
        public override string Name => "ContestModelChangeAnimationState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("state")]
		public string State { get; set; }

        public ContestModelChangeAnimationState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
        }
    }
}

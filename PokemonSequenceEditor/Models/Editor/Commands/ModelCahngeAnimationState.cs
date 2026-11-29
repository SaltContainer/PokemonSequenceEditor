using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelCahngeAnimationState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelCahngeAnimationState;
        public override string Name => "ModelCahngeAnimationState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("state")]
		public string State { get; set; }

        public ModelCahngeAnimationState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
        }
    }
}

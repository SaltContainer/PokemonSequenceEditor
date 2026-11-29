using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffBackGroundChangeAnimState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundChangeAnimState;
        public override string Name => "EffBackGroundChangeAnimState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("state")]
		public string State { get; set; }

        public EffBackGroundChangeAnimState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
        }
    }
}

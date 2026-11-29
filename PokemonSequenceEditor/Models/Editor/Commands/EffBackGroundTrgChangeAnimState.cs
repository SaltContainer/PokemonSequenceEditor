using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffBackGroundTrgChangeAnimState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundTrgChangeAnimState;
        public override string Name => "EffBackGroundTrgChangeAnimState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("target")]
		public string Target { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }

        public EffBackGroundTrgChangeAnimState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Target = bdspCommand.Macro.GetValue("target")?.ParseString() ?? string.Empty;
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
        }
    }
}

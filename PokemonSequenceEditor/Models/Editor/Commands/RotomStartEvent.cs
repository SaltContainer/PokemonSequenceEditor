using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RotomStartEvent : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RotomStartEvent;
        public override string Name => "RotomStartEvent";
        public override string Color => "darkred";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("effType")]
		public ROTOM_EFFECT EffType { get; set; }

        public RotomStartEvent(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            EffType = (ROTOM_EFFECT?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}

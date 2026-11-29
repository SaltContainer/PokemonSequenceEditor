using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BelugaSoundAddEvent : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BelugaSoundAddEvent;
        public override string Name => "BelugaSoundAddEvent";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("event")]
		public string Event { get; set; }

        public BelugaSoundAddEvent(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
			Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
        }
    }
}
